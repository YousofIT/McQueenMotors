using System.Net.Http.Json;
using McQueenMotors.Client.Models;

namespace McQueenMotors.Client.Services;

public class DashboardService
{
    private readonly HttpClient _httpClient;

    public DashboardService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DashboardModel?> GetDashboardAsync()
    {
        return await _httpClient
            .GetFromJsonAsync<DashboardModel>("api/Dashboard");
    }
}