using System.Net.Http.Json;
using McQueenMotors.Client.Models;
namespace McQueenMotors.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly TokenService _tokenService;
    private readonly JwtAuthenticationStateProvider _authenticationStateProvider;

    public AuthService(
        HttpClient httpClient,
        TokenService tokenService,
        JwtAuthenticationStateProvider authenticationStateProvider)
    {
        _httpClient = httpClient;
        _tokenService = tokenService;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<LoginResponseModel?> LoginAsync(
        LoginModel loginModel)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/login",
            loginModel);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var loginResponse = await response.Content
            .ReadFromJsonAsync<LoginResponseModel>();

        if (loginResponse is null ||
            string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            return null;
        }

        await _tokenService.SetTokenAsync(
            loginResponse.Token);

        _authenticationStateProvider.NotifyUserAuthentication(
            loginResponse.Token);

        return loginResponse;
    }

    public async Task LogoutAsync()
    {
        await _tokenService.RemoveTokenAsync();

        _authenticationStateProvider.NotifyUserLogout();
    }
    public async Task<bool> CreateEmployeeAsync(
    CreateEmployeeModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/employees",
            model);

        return response.IsSuccessStatusCode;
    }
}
