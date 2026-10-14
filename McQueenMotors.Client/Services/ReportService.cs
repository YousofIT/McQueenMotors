using System.Net.Http.Json;
using Microsoft.JSInterop;
using McQueenMotors.Client.Models;

namespace McQueenMotors.Client.Services;

public class ReportService
{
    private readonly HttpClient _httpClient;

    private readonly IJSRuntime _jsRuntime;

    public ReportService(
        HttpClient httpClient,
        IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
    }

    public async Task<ReportModel?> GetReportAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var url =
            $"api/Report?fromDate={fromDate:yyyy-MM-dd}" +
            $"&toDate={toDate:yyyy-MM-dd}";

        return await _httpClient
            .GetFromJsonAsync<ReportModel>(url);
    }

    public async Task DownloadPdfAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var url =
            $"api/Report/pdf?fromDate={fromDate:yyyy-MM-dd}" +
            $"&toDate={toDate:yyyy-MM-dd}";

        var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var pdfBytes =
            await response.Content.ReadAsByteArrayAsync();

        var fileName =
            $"McQueenMotors_Salgsrapport_" +
            $"{fromDate:yyyy-MM-dd}_" +
            $"{toDate:yyyy-MM-dd}.pdf";

        var base64 =
            Convert.ToBase64String(pdfBytes);

        await _jsRuntime.InvokeVoidAsync(
            "downloadFileFromBase64",
            fileName,
            "application/pdf",
            base64);
    }
}