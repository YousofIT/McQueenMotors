
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace McQueenMotors.Infrastructure.Identity;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public string CreateToken(
        string userId,
        string name,
        string email,
        string role,
        string securityStamp,
        bool mustChangePassword)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),

            new(ClaimTypes.NameIdentifier, userId),

            new(ClaimTypes.Name, name),

            new(ClaimTypes.Email, email),

            new(ClaimTypes.Role, role),

            new("security_stamp", securityStamp),

            new(
                "must_change_password",
                mustChangePassword ? "true" : "false")
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
