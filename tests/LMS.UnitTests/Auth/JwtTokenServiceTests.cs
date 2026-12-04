using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using LMS.BuildingBlocks.Contracts.Auth;
using LMS.BuildingBlocks.Domain.Entities.Identity;
using LMS.BuildingBlocks.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace LMS.UnitTests.Auth;

public class JwtTokenServiceTests
{
    private readonly JwtOptions _options;
    private readonly JwtTokenService _service;

    public JwtTokenServiceTests()
    {
        _options = new JwtOptions
        {
            Issuer = "LMS.TestPlatform",
            Audience = "LMS.TestPlatform.Client",
            SigningKey = "A_Very_Long_And_Secure_Key_For_Testing_Only_32_Chars!",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        };

        _service = new JwtTokenService(Options.Create(_options));
    }

    [Fact]
    public void GenerateAccessToken_ShouldContainAllExpectedClaims()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var roles = new[] { "Librarian", "Cataloger" };
        var permissions = new[] { "Catalog.View", "Catalog.Manage" };

        var tokenString = _service.GenerateAccessToken(
            userId,
            "test_librarian",
            "librarian@stanford.edu",
            tenantId,
            branchId,
            null,
            roles,
            permissions);

        tokenString.Should().NotBeNullOrWhiteSpace();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        jwt.Issuer.Should().Be(_options.Issuer);
        jwt.Audiences.Should().Contain(_options.Audience);
        jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value.Should().Be(userId.ToString());
        jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value.Should().Be("librarian@stanford.edu");
        jwt.Claims.First(c => c.Type == "tenant_id").Value.Should().Be(tenantId.ToString());
        jwt.Claims.First(c => c.Type == "branch_id").Value.Should().Be(branchId.ToString());
        jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).Should().BeEquivalentTo(roles);
        jwt.Claims.Where(c => c.Type == "permission").Select(c => c.Value).Should().BeEquivalentTo(permissions);
    }

    [Fact]
    public void ValidateToken_ShouldSucceed_WithCorrectSigningKey()
    {
        var userId = Guid.NewGuid();
        var tokenString = _service.GenerateAccessToken(
            userId, "user1", "user1@example.com", null, null, null, Array.Empty<string>(), Array.Empty<string>());

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _options.Issuer,
            ValidateAudience = true,
            ValidAudience = _options.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true
        };

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(tokenString, parameters, out var securityToken);

        principal.Should().NotBeNull();
        securityToken.Should().NotBeNull();
    }

    [Fact]
    public void ValidateToken_ShouldFail_WithTamperedSignature()
    {
        var userId = Guid.NewGuid();
        var tokenString = _service.GenerateAccessToken(
            userId, "user1", "user1@example.com", null, null, null, Array.Empty<string>(), Array.Empty<string>());

        var tamperedKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Another_Completely_Different_Key_32_Chars!"));
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _options.Issuer,
            ValidateAudience = true,
            ValidAudience = _options.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = tamperedKey,
            ValidateLifetime = false
        };

        var handler = new JwtSecurityTokenHandler();
        var act = () => handler.ValidateToken(tokenString, parameters, out _);

        act.Should().Throw<SecurityTokenInvalidSignatureException>();
    }

    [Fact]
    public void GenerateRefreshToken_ShouldProduceCryptographicallySecureToken()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        var refreshToken = _service.GenerateRefreshToken(userId, tenantId, "127.0.0.1");

        refreshToken.Should().NotBeNull();
        refreshToken.UserId.Should().Be(userId);
        refreshToken.TenantId.Should().Be(tenantId);
        refreshToken.Token.Should().NotBeNullOrWhiteSpace();
        refreshToken.Token.Length.Should().BeGreaterThan(40);
        refreshToken.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow.AddDays(6));
        refreshToken.IsRevoked.Should().BeFalse();
        refreshToken.IsExpired.Should().BeFalse();
        refreshToken.IsActive.Should().BeTrue();
    }
}
