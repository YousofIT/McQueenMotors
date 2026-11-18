
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

            if (jwt.ValidTo <= DateTime.UtcNow)
            {
                await _tokenService.RemoveTokenAsync();
                return CreateAnonymousState();
            }

            return CreateAuthenticatedState(jwt.Claims);
        }
        catch
        {
            await _tokenService.RemoveTokenAsync();
            return CreateAnonymousState();
        }
    }

    public void NotifyUserAuthentication(string token)
    {
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        NotifyAuthenticationStateChanged(
            Task.FromResult(CreateAuthenticatedState(jwt.Claims)));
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

        return new AuthenticationState(
            new ClaimsPrincipal(identity));
    }

    private static AuthenticationState CreateAnonymousState()
    {
        return new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity()));
    }
}
