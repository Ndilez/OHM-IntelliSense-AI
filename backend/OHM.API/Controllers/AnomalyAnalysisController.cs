
using Microsoft.AspNetCore.Mvc;
using OHM.Application.Services;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;

namespace OHM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnomalyAnalysisController : ControllerBase
{
    private readonly AnomalyAnalysisService _analysisService;
    private readonly IAnomalyAssessmentRepository _assessmentRepository;

    public AnomalyAnalysisController(
        AnomalyAnalysisService analysisService,
        IAnomalyAssessmentRepository assessmentRepository)
    {
        _analysisService = analysisService;
        _assessmentRepository = assessmentRepository;
    }

    [HttpPost("equipment/{equipmentId:guid}/run")]
    public async Task<IActionResult> RunAnalysis(
        Guid equipmentId,
        [FromQuery] DateTime startTime,
        [FromQuery] DateTime endTime,
        [FromQuery] int toleranceSeconds = 10,
        CancellationToken cancellationToken = default)
    {
        if (toleranceSeconds < 1 || toleranceSeconds > 300)
            return BadRequest("Tolerance must be between 1 and 300 seconds.");

        try
        {
            var count = await _analysisService.AnalyzeEquipmentAsync(
                equipmentId,
                startTime,
                endTime,
                TimeSpan.FromSeconds(toleranceSeconds),
                cancellationToken);

            return Ok(new
            {
                EquipmentId = equipmentId,
                AssessmentsSaved = count,
                Message = count == 0
                    ? "No complete measurement groups were available."
                    : "AI analysis completed successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { Error = ex.Message });
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(504, new
            {
                Error = "The AI engine request timed out."
            });
        }
    }

    [HttpGet("equipment/{equipmentId:guid}/assessments")]
    public async Task<IActionResult> GetAssessments(
        Guid equipmentId,
        [FromQuery] int count = 100,
        CancellationToken cancellationToken = default)
    {
        if (equipmentId == Guid.Empty)
            return BadRequest("Equipment ID is required.");

        if (count < 1 || count > 1000)
            return BadRequest("Count must be between 1 and 1000.");

        var assessments = await _assessmentRepository.GetByEquipmentIdAsync(
            equipmentId, count, cancellationToken);

        return Ok(assessments);
    }
}
