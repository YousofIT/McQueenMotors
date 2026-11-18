
using System.Net;
using System.Net.Http.Json;

namespace McQueenMotors.Client.Services;

// En besked i chatten.
public class AiChatTurn
{
    public string Role { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

// Svaret fra vores API.
public class AiChatResponse
{
    public string Answer { get; set; } = string.Empty;
}

// Kommunikationen mellem Blazor og AI-API'et.
public class AiChatService
{
    private readonly HttpClient _httpClient;

    public AiChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> AskAsync(
        string question,
        List<AiChatTurn> history,
        CancellationToken cancellationToken = default)
    {
        // Undgå tomme eller for lange spørgsmål.
        if (string.IsNullOrWhiteSpace(question) ||
            question.Length > 1000)
        {
            throw new ArgumentException(
                "Spørgsmålet skal indeholde 1-1000 tegn.");
        }

        // Send spørgsmålet og samtalehistorikken.
        using var response = await _httpClient.PostAsJsonAsync(
            "api/ai/chat",
            new
            {
                Question = question.Trim(),
                History = history.TakeLast(10).ToList()
            },
            cancellationToken);

        // Brugeren er ikke logget ind.
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "Du skal logge ind for at bruge McQueen AI.");
        }

        // Kun administratorer må bruge chatten.
        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException(
                "Kun administratorer har adgang til McQueen AI.");
        }

        // AI-tjenesten kan ikke svare lige nu.
        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new InvalidOperationException(
                "AI-tjenesten er midlertidigt utilgængelig.");
        }

        // Andre HTTP-fejl.
        response.EnsureSuccessStatusCode();

        // Læs AI'ens svar.
        var result = await response.Content
            .ReadFromJsonAsync<AiChatResponse>(
                cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(result?.Answer))
        {
            throw new InvalidOperationException(
                "AI'en returnerede ikke noget svar.");
        }

        return result.Answer;
    }
}
