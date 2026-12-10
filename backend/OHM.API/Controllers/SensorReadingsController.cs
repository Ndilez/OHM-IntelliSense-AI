
using Microsoft.AspNetCore.Mvc;
using OHM.Application.Services;

namespace OHM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorReadingsController : ControllerBase
{
    private readonly SensorReadingService _readingService;

    public SensorReadingsController(
        SensorReadingService readingService)
    {
        _readingService = readingService;
    }

    public record RecordReadingRequest(
        Guid SensorId,
        double Value,
        DateTime Timestamp);

    [HttpPost]
    public async Task<IActionResult> Record(
        [FromBody] RecordReadingRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var readingId = await _readingService.RecordReadingAsync(
                request.SensorId,
                request.Value,
                request.Timestamp,
                cancellationToken);

            return Created(
                $"/api/SensorReadings/{readingId}",
                new
                {
                    Id = readingId,
                    Message = "Sensor reading recorded successfully."
                });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
