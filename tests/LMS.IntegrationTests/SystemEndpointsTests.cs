using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using LMS.Api.Commands;
using LMS.BuildingBlocks.Contracts.System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace LMS.IntegrationTests;

public class SystemEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SystemEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetSystemInfo_ShouldReturn200OkWithValidMetadata()
    {
        var response = await _client.GetAsync("/api/v1/system/info");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var info = await response.Content.ReadFromJsonAsync<SystemInfoDto>();

        info.Should().NotBeNull();
        info!.Environment.Should().NotBeNullOrWhiteSpace();
        info.Version.Should().NotBeNullOrWhiteSpace();
        info.RuntimeFramework.Should().NotBeNullOrWhiteSpace();
        info.MachineName.Should().NotBeNullOrWhiteSpace();
        info.TimestampUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task GetSystemStatus_ShouldReturn200OkWithOperational()
    {
        var response = await _client.GetAsync("/api/v1/system/status");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var status = await response.Content.ReadFromJsonAsync<SystemStatusDto>();

        status.Should().NotBeNull();
        status!.Status.Should().Be("Operational");
        status.DatabaseConnected.Should().BeTrue();
    }

    [Fact]
    public async Task Request_ShouldIncludeCorrelationIdInResponseHeader()
    {
        const string customCorrelationId = "test-corr-id-987654";
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/system/info");
        request.Headers.Add("X-Correlation-Id", customCorrelationId);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.Should().ContainKey("X-Correlation-Id");
        response.Headers.GetValues("X-Correlation-Id").First().Should().Be(customCorrelationId);
    }

    [Fact]
    public async Task ErrorTest_ShouldReturn500WithRFC7807ProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/system/error-test");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");

        var content = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetails>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        problem.Should().NotBeNull();
        problem!.Status.Should().Be(500);
        problem.Title.Should().Be("Internal Server Error");
        problem.Extensions.Should().ContainKey("correlationId");
    }

    [Fact]
    public async Task ValidationTest_WithValidPayload_ShouldReturn200Ok()
    {
        var command = new TestValidationCommand("John Doe", "john.doe@example.com", 30);

        var response = await _client.PostAsJsonAsync("/api/v1/system/validation-test", command);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<TestValidationResponse>();
        body.Should().NotBeNull();
        body!.Message.Should().Contain("John Doe");
    }

    [Fact]
    public async Task ValidationTest_WithInvalidPayload_ShouldReturn400BadRequest_WithProblemDetails()
    {
        var invalidCommand = new TestValidationCommand("", "not-an-email", -5);

        var response = await _client.PostAsJsonAsync("/api/v1/system/validation-test", invalidCommand);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");

        var content = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetails>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        problem.Should().NotBeNull();
        problem!.Status.Should().Be(400);
        problem.Title.Should().Be("Validation Error");
        problem.Extensions.Should().ContainKey("errors");
    }
}
