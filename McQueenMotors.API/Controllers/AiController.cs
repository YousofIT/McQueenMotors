
using McQueenMotors.API.Services;
using McQueenMotors.Application.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace McQueenMotors.API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Roles = UserRoles.Admin)]
public class AiController : ControllerBase
{
    private readonly McQueenAiService _aiService;
    private readonly ILogger<AiController> _logger;

    public AiController(
        McQueenAiService aiService,
        ILogger<AiController> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    [HttpPost("chat")]
    [RequestSizeLimit(32768)]
    public async Task<IActionResult> Chat(
        [FromBody] AiChatRequest request,
        CancellationToken cancellationToken)
    {
        // Kontrollér brugerens spørgsmål.
        if (request == null ||
            string.IsNullOrWhiteSpace(request.Question) ||
            request.Question.Length > 1000)
        {
            return BadRequest(new
            {
                error = "Spørgsmålet skal indeholde 1-1000 tegn."
            });
        }

        // Begræns samtalehistorikken.
        if (request.History?.Count > 10 ||
            request.History?.Any(turn =>
                turn == null ||
                string.IsNullOrWhiteSpace(turn.Text) ||
                turn.Text.Length > 1000 ||
                (turn.Role != "user" &&
                 turn.Role != "assistant")) == true)
        {
            return BadRequest(new
            {
                error = "Samtalehistorikken er ugyldig."
            });
        }

        try
        {
            // Send spørgsmålet til AI-servicen.
            var answer = await _aiService.AskAsync(
                request,
                cancellationToken);

            // Returnér svaret til Blazor.
            return Ok(new
            {
                answer
            });
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Brugeren har afbrudt forespørgslen.
            throw;
        }
        catch (Exception ex)
        {
            // Gem fejlen i serverloggen.
            _logger.LogError(
                ex,
                "Der opstod en fejl i McQueen AI.");

            // Vis ikke tekniske oplysninger til brugeren.
            return StatusCode(503, new
            {
                error = "AI-tjenesten er midlertidigt utilgængelig. " +
                        "Prøv igen senere."
            });
        }
    }
}
