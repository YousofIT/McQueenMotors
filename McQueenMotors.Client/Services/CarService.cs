using System.Net.Http.Json;
using McQueenMotors.Client.Models;

namespace McQueenMotors.Client.Services;

public class CarService
{
    private readonly HttpClient _httpClient;

    public CarService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<CarModel>> GetAllAsync()
    {
        var cars = await _httpClient
            .GetFromJsonAsync<IEnumerable<CarModel>>("api/Car");

        return cars ?? Enumerable.Empty<CarModel>();
    }

    public async Task<CarModel?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync(
            $"api/Car/{id}");

        if (response.StatusCode ==
            System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<CarModel>();
    }

    public async Task<CarModel?> CreateAsync(
        CreateCarModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Car",
            model);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<CarModel>();
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateCarModel model)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/Car/{id}",
            model);

        return response.IsSuccessStatusCode;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/Car/{id}");

        return response.IsSuccessStatusCode;
    }
    public async Task<string?> UploadImageAsync(
        int carId,
        Stream fileStream,
        string fileName)
    {
        using var content = new MultipartFormDataContent();

        using var fileContent =
            new StreamContent(fileStream);

        content.Add(
            fileContent,
            "image",
            fileName);

        var response = await _httpClient.PostAsync(
            $"api/Car/{carId}/image",
            content);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadAsStringAsync();
    }
}