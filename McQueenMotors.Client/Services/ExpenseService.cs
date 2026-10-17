using System.Net.Http.Json;
using McQueenMotors.Client.Models;

namespace McQueenMotors.Client.Services;

public class ExpenseService
{
    private readonly HttpClient _httpClient;

    public ExpenseService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ExpenseModel>> GetAllAsync()
    {
        var expenses = await _httpClient
            .GetFromJsonAsync<IEnumerable<ExpenseModel>>(
                "api/Expense");

        return expenses ?? Enumerable.Empty<ExpenseModel>();
    }

    public async Task<bool> CreateAsync(
        CreateExpenseModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Expense",
            model);

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<ExpenseModel>> GetByCarIdAsync(
        int carId)
    {
        var expenses = await _httpClient
            .GetFromJsonAsync<IEnumerable<ExpenseModel>>(
                $"api/Expense/car/{carId}");

        return expenses ?? Enumerable.Empty<ExpenseModel>();
    }
}