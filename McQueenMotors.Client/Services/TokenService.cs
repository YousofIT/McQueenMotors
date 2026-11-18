
using Microsoft.JSInterop;

namespace McQueenMotors.Client.Services;

public class TokenService
{
    private const string TokenKey = "authToken";

    private readonly IJSRuntime _jsRuntime;

    public TokenService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    // Gemmer token alt efter om Husk mig er valgt.
    public async Task SetTokenAsync(string token, bool rememberMe)
    {
        // Fjerner et eventuelt gammelt token.
        await RemoveTokenAsync();

        if (rememberMe)
        {
            await _jsRuntime.InvokeVoidAsync(
                "localStorage.setItem", TokenKey, token);
        }
        else
        {
            await _jsRuntime.InvokeVoidAsync(
                "sessionStorage.setItem", TokenKey, token);
        }
    }

    // Henter token fra browseren.
    public async Task<string?> GetTokenAsync()
    {
        var token = await _jsRuntime.InvokeAsync<string?>(
            "sessionStorage.getItem", TokenKey);

        if (!string.IsNullOrEmpty(token))
        {
            return token;
        }

        return await _jsRuntime.InvokeAsync<string?>(
            "localStorage.getItem", TokenKey);
    }

    // Fjerner token ved logout.
    public async Task RemoveTokenAsync()
    {
        await _jsRuntime.InvokeVoidAsync(
            "localStorage.removeItem", TokenKey);

        await _jsRuntime.InvokeVoidAsync(
            "sessionStorage.removeItem", TokenKey);
    }
}
