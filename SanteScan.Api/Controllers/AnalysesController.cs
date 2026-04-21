using Microsoft.AspNetCore.Mvc;
using SanteScan.Api.Services.Interfaces;

namespace SanteScan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysesController : ControllerBase
{
    private readonly IAnalysisWorkflow _workflow;

    public AnalysesController(IAnalysisWorkflow workflow)
    {
        _workflow = workflow;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file, [FromQuery] string? userId)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Fichier invalide.");

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _workflow.ProcessNewUploadAsync(stream, file.FileName, userId);

            return Ok(new
            {
                id = result.Id,
                status = result.Status,
                summary = result.AiSummary
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erreur interne : {ex.Message}");
        }
    }
}