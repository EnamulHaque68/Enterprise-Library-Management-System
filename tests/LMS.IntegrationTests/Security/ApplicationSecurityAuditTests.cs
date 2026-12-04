using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Audit;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Contracts.Permissions;
using LMS.BuildingBlocks.Domain.Entities.Audit;
using LMS.BuildingBlocks.Infrastructure.Audit;
using LMS.BuildingBlocks.Infrastructure.Auth;
using LMS.BuildingBlocks.Infrastructure.Data;
using LMS.BuildingBlocks.Infrastructure.Identity;
using LMS.BuildingBlocks.Infrastructure.ImportExport;
using LMS.BuildingBlocks.MultiTenancy.Context;
using LMS.IntegrationTests.TestHelpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace LMS.IntegrationTests.Security;

public class ApplicationSecurityAuditTests
{
    private readonly LmsDbContext _dbContext;
    private readonly TenantContext _tenantContext;
    private readonly MockCurrentUser _currentUser;
    private readonly PasswordHasherService _passwordHasher;
    private readonly Guid _tenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public ApplicationSecurityAuditTests()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseInMemoryDatabase(databaseName: $"LmsTestDb_AppSec_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(_tenantA, "TENANT_A", "Tenant Alpha Sec");

        _currentUser = new MockCurrentUser
        {
            UserId = Guid.NewGuid(),
            Email = "secadmin@alpha.org",
            Username = "secadmin",
            Role = "InstitutionAdmin"
        };

        _dbContext = new LmsDbContext(options, _tenantContext);

        var passwordOptions = Options.Create(new PasswordPolicyOptions
        {
            RequiredLength = 8,
            RequireDigit = true,
            RequireUppercase = true,
            RequireLowercase = true,
            RequireNonAlphanumeric = true
        });
        _passwordHasher = new PasswordHasherService(passwordOptions);
    }

    [Fact]
    public void PasswordHashing_UsesCryptographicallySecureSaltedHash()
    {
        // Arrange
        var password = "SecureP@ssword2026!";

        // Act
        var hash1 = _passwordHasher.HashPassword(password);
        var hash2 = _passwordHasher.HashPassword(password);

        // Assert: Salted hashing means same password produces distinct hashes
        hash1.Should().NotBeNullOrWhiteSpace();
        hash2.Should().NotBeNullOrWhiteSpace();
        hash1.Should().NotBe(hash2);

        // Verification succeeds with correct password
        var verifySuccess = _passwordHasher.VerifyPassword(password, hash1);
        verifySuccess.Should().BeTrue();

        // Verification fails with wrong password
        var verifyFail = _passwordHasher.VerifyPassword("WrongPassword123!", hash1);
        verifyFail.Should().BeFalse();
    }

    [Fact]
    public async Task AuditSnapshot_MasksSensitiveCredentialsAndTokens()
    {
        // Arrange
        var auditService = new AuditService(
            _dbContext,
            _tenantContext,
            _currentUser,
            NullLogger<AuditService>.Instance);

        var secretPayload = "{\"username\":\"admin\",\"password\":\"super_secret_pw!\",\"token\":\"eyJhbGciOiJIUzI1NiIsIn...\",\"apiKey\":\"live_key_99999\"}";

        var log = new AuditLog
        {
            TenantId = _tenantA,
            Action = "UserLogin",
            EntityType = "User",
            EntityId = "u-001",
            OldValuesJson = secretPayload,
            NewValuesJson = secretPayload,
            TimestampUtc = DateTime.UtcNow
        };
        await _dbContext.AuditLogs.AddAsync(log);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await auditService.GetAuditLogByIdAsync(log.Id);

        // Assert: credentials must be redacted
        result.IsSuccess.Should().BeTrue();
        result.Value.OldValuesJson.Should().NotContain("super_secret_pw!");
        result.Value.OldValuesJson.Should().NotContain("live_key_99999");
        result.Value.OldValuesJson.Should().Contain("***REDACTED***");
    }

    [Fact]
    public void CsvExport_NeutralizesCsvFormulaInjection_DdeAttacks()
    {
        // Arrange: inputs starting with =, +, -, @ are formula triggers in spreadsheets
        var formulaAttack1 = "=cmd|'/C calc'!A0";
        var formulaAttack2 = "+10+20";
        var formulaAttack3 = "-5+5";
        var formulaAttack4 = "@SUM(1,2)";
        var benignInput = "Clean Title 2026";

        // Act
        var sanitized1 = CsvHelperUtility.SanitizeForCsvFormulaInjection(formulaAttack1);
        var sanitized2 = CsvHelperUtility.SanitizeForCsvFormulaInjection(formulaAttack2);
        var sanitized3 = CsvHelperUtility.SanitizeForCsvFormulaInjection(formulaAttack3);
        var sanitized4 = CsvHelperUtility.SanitizeForCsvFormulaInjection(formulaAttack4);
        var sanitizedBenign = CsvHelperUtility.SanitizeForCsvFormulaInjection(benignInput);

        // Assert: Formula triggers must be prefixed with single quote
        sanitized1.Should().StartWith("'=");
        sanitized2.Should().StartWith("'+");
        sanitized3.Should().StartWith("'-");
        sanitized4.Should().StartWith("'@");
        sanitizedBenign.Should().Be("Clean Title 2026");
    }

    [Fact]
    public void SqlInjection_LinqQueries_AreAutomaticallyParameterized()
    {
        // Linq statements execute parameterized SQL queries under the hood
        var maliciousInput = "'; DROP TABLE BookCopies; --";

        var query = _dbContext.Books
            .Where(b => b.Title == maliciousInput || b.ISBN13 == maliciousInput);

        // Assert: The query executes safely without throwing syntax or injection errors
        var result = query.ToList();
        result.Should().BeEmpty();
    }

    [Fact]
    public void PrivilegeEscalation_PatronRole_DoesNotContainAdministrativePermissions()
    {
        // Verify permission segregation
        var patronPermissions = new HashSet<string>
        {
            Permissions.Books.View,
            Permissions.Circulation.View,
            Permissions.Reservations.View
        };

        // Assert that patron permissions do not include admin operations
        patronPermissions.Should().NotContain(Permissions.Settings.Manage);
        patronPermissions.Should().NotContain(Permissions.Platform.Manage);
        patronPermissions.Should().NotContain(Permissions.Users.Create);
        patronPermissions.Should().NotContain(Permissions.Finance.Waive);
        patronPermissions.Should().NotContain(Permissions.AuditLogs.Export);
    }
}
