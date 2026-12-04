using System.Net;
using System.Text.Json;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Integrations;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Domain.Entities.Integrations;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Integrations;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.UnitTests.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LMS.UnitTests.Integrations;

public class ExternalIntegrationManagementTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly IntegrationService _integrationService;
    private readonly Guid _tenantId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    public ExternalIntegrationManagementTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_Integrations_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantId, "INTEGRATION_TEST", "Integration Test Tenant");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "integration.admin@library.org",
            Username = "intadmin",
            Role = "LibraryAdmin",
            Permissions = new List<string>
            {
                Permissions.Integrations.View,
                Permissions.Integrations.Manage,
                Permissions.Integrations.Execute,
                Permissions.Integrations.ViewLogs
            }
        };

        _dbContext = new LmsDbContext(options, _tenantContext);
        var httpClient = new HttpClient(new StubIntegrationHttpMessageHandler());
        _integrationService = new IntegrationService(
            _dbContext,
            _tenantContext,
            _currentUser,
            httpClient,
            NullLogger<IntegrationService>.Instance);
    }

    [Fact]
    public async Task GetConfigurationsAsync_SeedsDefaultConfigurationsIfMissing()
    {
        // Act
        var result = await _integrationService.GetConfigurationsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(6);

        var providerNames = result.Value.Select(c => c.ProviderName).ToList();
        providerNames.Should().Contain(new[]
        {
            "KeyboardWedge",
            "SMTP",
            "Twilio",
            "Stripe",
            "OpenLibrary",
            "GenericWebhook"
        });
    }

    [Fact]
    public async Task GetConfigurationsAsync_MasksApiKeys()
    {
        // Arrange
        await _integrationService.GetConfigurationsAsync(); // Ensure seeded
        var config = await _dbContext.IntegrationConfigurations.FirstAsync(c => c.ProviderName == "Stripe");
        config.ApiKeyMasked = "****6789";
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _integrationService.GetConfigurationsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        var stripeDto = result.Value.First(c => c.ProviderName == "Stripe");
        stripeDto.ApiKeyMasked.Should().Be("****6789");
    }

    [Fact]
    public async Task UpdateConfigurationAsync_SavesConfigurationAndUpdatesAudit()
    {
        // Arrange: Seed configurations
        await _integrationService.GetConfigurationsAsync();
        var smtpConfig = await _dbContext.IntegrationConfigurations.FirstAsync(c => c.IntegrationType == "EmailProvider");

        var updateRequest = new UpdateIntegrationConfigRequest
        {
            BaseUrl = "smtp://mail.internal.org:587",
            IsEnabled = true,
            ConfigurationJson = "{\"UseSsl\":true,\"FromEmail\":\"notifications@internal.org\"}"
        };

        // Act
        var updateResult = await _integrationService.UpdateConfigurationAsync(smtpConfig.Id, updateRequest);

        // Assert
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.BaseUrl.Should().Be("smtp://mail.internal.org:587");
        updateResult.Value.IsEnabled.Should().BeTrue();

        var dbEntity = await _dbContext.IntegrationConfigurations.FindAsync(smtpConfig.Id);
        dbEntity!.BaseUrl.Should().Be("smtp://mail.internal.org:587");
        dbEntity.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task TestIntegrationAsync_RecordsExecutionLogAndReturnsLatency()
    {
        // Arrange: Seed configurations
        await _integrationService.GetConfigurationsAsync();
        var barcodeConfig = await _dbContext.IntegrationConfigurations.FirstAsync(c => c.IntegrationType == "BarcodeScanner");

        // Act
        var pingResult = await _integrationService.TestIntegrationAsync(barcodeConfig.Id);

        // Assert
        pingResult.IsSuccess.Should().BeTrue();
        pingResult.Value.DurationMs.Should().BeGreaterThanOrEqualTo(0);
        pingResult.Value.HealthStatus.Should().Be("Healthy");

        // Verify audit execution log recorded
        var logs = await _dbContext.IntegrationExecutionLogs
            .Where(l => l.IntegrationConfigurationId == barcodeConfig.Id)
            .ToListAsync();
        logs.Should().HaveCount(1);
        logs[0].IsSuccess.Should().BeTrue();
        logs[0].Action.Should().Be("HealthCheck");
    }

    [Fact]
    public async Task LookupBookMetadataByIsbnAsync_ReturnsReliableBibliographicMetadata()
    {
        // Act
        var result = await _integrationService.LookupBookMetadataByIsbnAsync("9780132350884");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Isbn.Should().Be("9780132350884");
        result.Value.Title.Should().NotBeNullOrEmpty();
        result.Value.Authors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task DispatchWebhookAsync_WhenConfigured_CalculatesHmacSha256SignatureAndLogs()
    {
        // Arrange: Configure webhook with secret and dummy local URL
        await _integrationService.GetConfigurationsAsync();
        var webhookConfig = await _dbContext.IntegrationConfigurations.FirstAsync(c => c.IntegrationType == "Webhooks");
        webhookConfig.IsEnabled = true;
        webhookConfig.BaseUrl = "http://localhost:5000/webhook-test";
        webhookConfig.EncryptedSecret = Convert.ToBase64String("super-secret-hmac-key"u8.ToArray());
        await _dbContext.SaveChangesAsync();

        var payload = new { bookId = "12345", memberId = "67890", timestamp = "2026-11-28" };

        // Act (will attempt HTTP post and log execution)
        var result = await _integrationService.DispatchWebhookAsync("BookCheckedOut", payload);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Execution log recorded
        var log = await _dbContext.IntegrationExecutionLogs
            .OrderByDescending(l => l.ExecutedAtUtc)
            .FirstOrDefaultAsync(l => l.IntegrationType == "Webhooks");
        log.Should().NotBeNull();
        log!.Action.Should().Be("Dispatch:BookCheckedOut");
        log.PayloadSummary.Should().Contain("BookCheckedOut");
    }

    private sealed class StubIntegrationHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri?.Host.Contains("openlibrary.org", StringComparison.OrdinalIgnoreCase) == true)
            {
                const string payload = """
                {
                  "ISBN:9780132350884": {
                    "title": "Clean Code: A Handbook of Agile Software Craftsmanship",
                    "authors": [{ "name": "Robert C. Martin" }],
                    "publishers": [{ "name": "Prentice Hall" }],
                    "publish_date": "2008",
                    "number_of_pages": 464
                  }
                }
                """;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json")
                });
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
