
using Microsoft.AspNetCore.Mvc;
using OHM.Application.Services;
using OHM.Domain.Entities;
using OHM.Domain.Enums;

namespace OHM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorsController : ControllerBase
{
    private readonly SensorService _sensorService;
    private readonly SensorReadingService _readingService;

    public SensorsController(
        SensorService sensorService,
        SensorReadingService readingService)
    {
        _sensorService = sensorService;
        _readingService = readingService;
    }

    // Register a new sensor for industrial equipment.
    [HttpPost]
    public async Task<IActionResult> RegisterSensor(
        [FromBody] RegisterSensorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var sensor = new Sensor(
                request.EquipmentId,
                request.SensorCode,
                request.Type,
                request.Unit,
                request.MeasurementRangeMin,
                request.MeasurementRangeMax);

            var id = await _sensorService.RegisterSensorAsync(
                sensor, cancellationToken);

            return CreatedAtAction(
                nameof(GetSensor),
                new { id },
                new { Id = id, Message = "Sensor registered successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // Retrieve a sensor by its ID.
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetSensor(
        Guid id,
        CancellationToken cancellationToken)
    {
        var sensor = await _sensorService.GetSensorAsync(
            id, cancellationToken);

        return sensor is null ? NotFound() : Ok(sensor);
    }

    // Retrieve all sensors belonging to equipment.
    [HttpGet("equipment/{equipmentId:guid}")]
    public async Task<IActionResult> GetByEquipment(
        Guid equipmentId,
        CancellationToken cancellationToken)
    {
        var sensors = await _sensorService.GetSensorsByEquipmentAsync(
            equipmentId, cancellationToken);

        return Ok(sensors);
    }

    // Record a sensor measurement.
    [HttpPost("{sensorId:guid}/readings")]
    public async Task<IActionResult> RecordReading(
        Guid sensorId,
        [FromBody] RecordSensorReadingRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await _readingService.RecordReadingAsync(
                sensorId,
                request.Value,
                request.Timestamp,
                cancellationToken);

            return Ok(new
            {
                Id = id,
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    // Retrieve the most recent sensor readings.
    [HttpGet("{sensorId:guid}/readings")]
    public async Task<IActionResult> GetRecentReadings(
        Guid sensorId,
        [FromQuery] int count = 100,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var readings = await _readingService.GetRecentReadingsAsync(
                sensorId, count, cancellationToken);

            return Ok(readings);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}

public class RegisterSensorRequest
{
    public Guid EquipmentId { get; set; }
    public string SensorCode { get; set; } = string.Empty;
    public SensorType Type { get; set; }
    public string Unit { get; set; } = string.Empty;
    public double MeasurementRangeMin { get; set; }
    public double MeasurementRangeMax { get; set; }
}

public class RecordSensorReadingRequest
{
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
}
