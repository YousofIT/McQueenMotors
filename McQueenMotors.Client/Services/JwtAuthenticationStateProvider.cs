using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
namespace McQueenMotors.Client.Services;

public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly TokenService _tokenService;

    public JwtAuthenticationStateProvider(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenService.GetTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
        {
            return CreateAnonymousState();
        }

        try
        {
            var claims = ParseClaimsFromJwt(token).ToList();

            if (IsTokenExpired(claims))
            {
                await _tokenService.RemoveTokenAsync();
                return CreateAnonymousState();
            }

            return CreateAuthenticatedState(claims);
        }
        catch
        {
            await _tokenService.RemoveTokenAsync();
            return CreateAnonymousState();
        }
    }

    public void NotifyUserAuthentication(string token)
    {
        var claims = ParseClaimsFromJwt(token).ToList();

        NotifyAuthenticationStateChanged(
            Task.FromResult(CreateAuthenticatedState(claims)));
    }

    public void NotifyUserLogout()
    {
        NotifyAuthenticationStateChanged(
            Task.FromResult(CreateAnonymousState()));
    }

    private static AuthenticationState CreateAuthenticatedState(
        IEnumerable<Claim> claims)
    {
        var identity = new ClaimsIdentity(
    claims,
    "jwt",
    ClaimTypes.Name,
    ClaimTypes.Role);
        var user = new ClaimsPrincipal(identity);

        return new AuthenticationState(user);
    }

    private static AuthenticationState CreateAnonymousState()
    {
        var anonymous = new ClaimsPrincipal(
            new ClaimsIdentity());

        return new AuthenticationState(anonymous);
    }

    private static bool IsTokenExpired(IEnumerable<Claim> claims)
    {
        var expirationClaim = claims.FirstOrDefault(
            claim => claim.Type == "exp");

        if (expirationClaim is null)
        {
            return true;
        }

        if (!long.TryParse(
                expirationClaim.Value,
                out var expirationSeconds))
        {
            return true;
        }

        var expirationTime =
            DateTimeOffset.FromUnixTimeSeconds(expirationSeconds);

        return expirationTime <= DateTimeOffset.UtcNow;
    }

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var parts = jwt.Split('.');

        if (parts.Length != 3)
        {
            throw new FormatException(
                "JWT-tokenet har ugyldigt format.");
        }

        var payload = parts[1]
            .Replace('-', '+')
            .Replace('_', '/');

        switch (payload.Length % 4)
        {
            case 2:
                payload += "==";
                break;

            case 3:
                payload += "=";
                break;
        }

        var jsonBytes = Convert.FromBase64String(payload);

        var keyValuePairs =
            JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                jsonBytes)
            ?? new Dictionary<string, JsonElement>();

        var claims = new List<Claim>();

        foreach (var pair in keyValuePairs)
        {
            if (pair.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var value in pair.Value.EnumerateArray())
                {
                    claims.Add(
                        new Claim(
                            pair.Key,
                            value.ToString()));
                }
            }
            else
            {
                claims.Add(
                    new Claim(
                        pair.Key,
                        pair.Value.ToString()));
            }
        }

        return claims;
    }
}
