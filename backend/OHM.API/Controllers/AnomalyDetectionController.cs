
using Microsoft.AspNetCore.Mvc;
using OHM.Application.DTOs;
using OHM.Application.Interfaces;

namespace OHM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnomalyDetectionController : ControllerBase
{
    private readonly IAnomalyDetectionClient _aiClient;
    private readonly ILogger<AnomalyDetectionController> _logger;

    public AnomalyDetectionController(
        IAnomalyDetectionClient aiClient,
        ILogger<AnomalyDetectionController> logger)
    {
        _aiClient = aiClient;
        _logger = logger;
    }

    [HttpPost("predict")]
    [ProducesResponseType(typeof(AnomalyPredictionResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(502)]
    [ProducesResponseType(504)]
    public async Task<IActionResult> Predict(
        [FromBody] AnomalyPredictionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Readings is null || request.Readings.Count == 0)
        {
            return BadRequest(new
            {
                message = "At least one sensor reading is required."
            });
        }

        // Current pump model expects:
        // vibration, temperature, pressure.
        foreach (var reading in request.Readings)
        {
            if (reading is null || reading.Count != 3)
            {
                return BadRequest(new
                {
                    message = "Each reading must contain exactly three values: vibration, temperature and pressure."
                });
            }

            if (reading.Any(value => !double.IsFinite(value)))
            {
                return BadRequest(new
                {
                    message = "Sensor readings must contain finite numeric values."
                });
            }
        }

        try
        {
            var result = await _aiClient.PredictAsync(
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(
                exception,
                "The Python AI engine returned an unsuccessful response.");

            return StatusCode(502, new
            {
                message = "The AI engine could not process the prediction request.",
                upstreamStatus = exception.StatusCode?.ToString()
            });
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                "The Python AI engine request timed out.");

            return StatusCode(504, new
            {
                message = "The AI engine request timed out."
            });
        }
    }
}
