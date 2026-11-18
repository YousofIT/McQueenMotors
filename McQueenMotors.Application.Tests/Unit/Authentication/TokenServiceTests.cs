
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using McQueenMotors.Application.Constants;
using McQueenMotors.Infrastructure.Configuration;
using McQueenMotors.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.Authentication;

public class TokenServiceTests
{
    // Vi bruger en testnøgle, ikke systemets rigtige JWT-nøgle.
    private const string TestKey =
        "McQueenMotors-Test-Secret-Key-For-JWT-123456";

    private const string TestIssuer = "McQueenMotors.Tests";
    private const string TestAudience = "McQueenMotors.Tests.Client";

    // TEST 1 - Risk-based Testing
    // Tokenet skal have en gyldig digital signatur.
    [Fact]
    public void CreateToken_ValidUser_CreatesValidSignedToken()
    {
        // Arrange
        var service = CreateService();

        // Act
        var token = service.CreateToken(
            "admin-1",
            "Administrator",
            "admin@example.test",
            UserRoles.Admin,
            "security-stamp-123",
            false);

        var handler = new JwtSecurityTokenHandler();

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(TestKey)),

            ValidateIssuer = true,
            ValidIssuer = TestIssuer,

            ValidateAudience = true,
            ValidAudience = TestAudience,

            ValidateLifetime = true,
            RequireSignedTokens = true,
            ClockSkew = TimeSpan.Zero
        };

        // Assert
        var principal = handler.ValidateToken(
            token,
            validationParameters,
            out var validatedToken);

        var jwt = Assert.IsType<JwtSecurityToken>(
            validatedToken);

        Assert.NotNull(principal);

        Assert.Equal(
            SecurityAlgorithms.HmacSha256,
            jwt.Header.Alg);

        Assert.Equal(TestIssuer, jwt.Issuer);
        Assert.Contains(TestAudience, jwt.Audiences);
    }

    // TEST 2 - Black-box Testing
    // Tokenet skal indeholde de rigtige brugeroplysninger.
    [Fact]
    public void CreateToken_ValidUser_ContainsCorrectClaims()
    {
        // Arrange
        var service = CreateService();

        // Act
        var token = service.CreateToken(
            "admin-1",
            "Administrator",
            "admin@example.test",
            UserRoles.Admin,
            "security-stamp-123",
            false);

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(token);

        // Assert
        Assert.Contains(jwt.Claims, claim =>
            claim.Type == JwtRegisteredClaimNames.Sub &&
            claim.Value == "admin-1");

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == ClaimTypes.Email &&
            claim.Value == "admin@example.test");

        Assert.Contains(jwt.Claims, claim =>
            (claim.Type == ClaimTypes.Role ||
             claim.Type == "role") &&
            claim.Value == UserRoles.Admin);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == "security_stamp" &&
            claim.Value == "security-stamp-123");
    }

    // TEST 3 - Decision Table Testing
    // Krav om adgangskodeskift skal have korrekt værdi.
    [Fact]
    public void CreateToken_MustChangePassword_StoresCorrectFlag()
    {
        // Arrange
        var service = CreateService();
        var handler = new JwtSecurityTokenHandler();

        // Act
        var normalToken = service.CreateToken(
            "admin-1",
            "Administrator",
            "admin@example.test",
            UserRoles.Admin,
            "security-stamp-123",
            false);

        var passwordChangeToken = service.CreateToken(
            "admin-1",
            "Administrator",
            "admin@example.test",
            UserRoles.Admin,
            "security-stamp-123",
            true);

        var normalJwt = handler.ReadJwtToken(normalToken);

        var passwordChangeJwt =
            handler.ReadJwtToken(passwordChangeToken);

        // Assert
        Assert.Equal(
            "false",
            GetPasswordChangeFlag(normalJwt));

        Assert.Equal(
            "true",
            GetPasswordChangeFlag(passwordChangeJwt));
    }

    // HJÆLPEMETODER

    private static TokenService CreateService()
    {
        var settings = new JwtSettings
        {
            Key = TestKey,
            Issuer = TestIssuer,
            Audience = TestAudience,
            ExpiryMinutes = 60
        };

        return new TokenService(Options.Create(settings));
    }

    private static string GetPasswordChangeFlag(
        JwtSecurityToken token)
    {
        return token.Claims.Single(claim =>
            claim.Type == "must_change_password").Value;
    }
}
