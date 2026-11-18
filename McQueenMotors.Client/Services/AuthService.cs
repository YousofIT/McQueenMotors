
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
        LoginModel loginModel, bool rememberMe)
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
            loginResponse.Token, rememberMe);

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

    public async Task<List<EmployeeModel>> GetEmployeesAsync()
    {
        var employees = await _httpClient
            .GetFromJsonAsync<List<EmployeeModel>>(
                "api/Auth/employees");

        return employees ?? new List<EmployeeModel>();
    }

    public async Task<List<EmployeeModel>> GetActiveEmployeesAsync()
    {
        var employees = await _httpClient
            .GetFromJsonAsync<List<EmployeeModel>>(
                "api/Auth/employees/active");

        return employees ?? new List<EmployeeModel>();
    }

    public async Task<EmployeeModel?> GetEmployeeByIdAsync(
        string employeeId)
    {
        var response = await _httpClient.GetAsync(
            $"api/Auth/employees/{Uri.EscapeDataString(employeeId)}");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<EmployeeModel>();
    }

    public async Task<bool> SetEmployeeActiveStatusAsync(
        string employeeId,
        bool isActive)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/Auth/employees/{Uri.EscapeDataString(employeeId)}/status",
            isActive);

        return response.IsSuccessStatusCode;
    }
}
