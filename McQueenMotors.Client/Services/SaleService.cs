using System.Net;
using System.Net.Http.Json;
using McQueenMotors.Client.Models;

namespace McQueenMotors.Client.Services;

public class SaleService
{
    private readonly HttpClient _httpClient;

    public SaleService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<SaleModel>> GetAllAsync()
    {
        var sales = await _httpClient
            .GetFromJsonAsync<IEnumerable<SaleModel>>(
                "api/Sale");

        return sales ?? Enumerable.Empty<SaleModel>();
    }

    public async Task<bool> CreateAsync(
        CreateSaleModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Sale",
            model);

        return response.IsSuccessStatusCode;
    }

    public async Task<SaleModel?> GetByCarIdAsync(
        int carId)
    {
        var response = await _httpClient.GetAsync(
            $"api/Sale/car/{carId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<SaleModel>();
    }
}