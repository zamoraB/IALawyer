using System.Security.Claims;
using AsistenteJuridico.Core.DTOs;
using AsistenteJuridico.Services.Orchestration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsistenteJuridico.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsultaController : ControllerBase
{
    private readonly ConsultaOrchestrator _orchestrator;
    private readonly ILogger<ConsultaController> _logger;

    public ConsultaController(ConsultaOrchestrator orchestrator, ILogger<ConsultaController> logger)
    {
        _orchestrator = orchestrator;
        _logger       = logger;
    }

    /// <summary>POST /api/consulta — analyze a legal case and return AI-grounded response.</summary>
    [HttpPost]
    public async Task<ActionResult<ConsultaResponse>> Analyze(
        [FromBody] ConsultaRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

        try
        {
            var result = await _orchestrator.ProcessAsync(request.CaseText, userId, cancellationToken);

            var response = new ConsultaResponse
            {
                LegalArea           = result.LegalArea,
                Keywords            = result.Keywords,
                Answer              = result.RawAnswer,
                InsufficientEvidence = result.InsufficientEvidence,
                Disclaimer          = result.Disclaimer,
                Citations           = result.Citations.Select(c => new CitationDto
                {
                    Law        = c.Law,
                    Article    = c.Article,
                    SourceName = c.SourceName,
                    Url        = c.Url
                }).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Consulta processing failed for user {UserId}", userId);
            return StatusCode(500, new { error = "An error occurred processing the request." });
        }
    }
}
