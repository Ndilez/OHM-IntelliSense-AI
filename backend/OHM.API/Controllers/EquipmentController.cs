
using Microsoft.AspNetCore.Mvc;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;

namespace OHM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _equipmentService;
    private readonly ILogger<EquipmentController> _logger;

    public EquipmentController(
        IEquipmentService equipmentService,
        ILogger<EquipmentController> logger)
    {
        _equipmentService = equipmentService;
        _logger = logger;
    }

    // GET: api/equipment
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var equipment = await _equipmentService.GetAllEquipmentAsync(
            cancellationToken);

        return Ok(equipment);
    }

    // GET: api/equipment/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var equipment = await _equipmentService.GetEquipmentAsync(
            id, cancellationToken);

        if (equipment is null)
        {
            return NotFound(new
            {
                Message = $"Equipment with ID {id} was not found."
            });
        }

        return Ok(equipment);
    }

    // POST: api/equipment
    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] RegisterEquipmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            IndustrialEquipment equipment = request.EquipmentType
                .Trim()
                .ToLowerInvariant() switch
            {
                "pump" => new Pump(
                    request.EquipmentCode,
                    request.Name,
                    request.Manufacturer,
                    request.Model,
                    request.InstallationDate,
                    request.RatedFlowRate!.Value,
                    request.RatedHead!.Value,
                    request.RatedPower!.Value,
                    request.OperatingSpeed!.Value),

                "electricmotor" => new ElectricMotor(
                    request.EquipmentCode,
                    request.Name,
                    request.Manufacturer,
                    request.Model,
                    request.InstallationDate,
                    request.RatedPower!.Value,
                    request.RatedVoltage!.Value,
                    request.RatedCurrent!.Value,
                    request.RatedSpeed!.Value,
                    request.PowerFactor!.Value),

                _ => throw new ArgumentException(
                    "Equipment type must be 'pump' or 'electricmotor'.")
            };

            var id = await _equipmentService.RegisterEquipmentAsync(
                equipment, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                new { Id = id, Message = "Equipment registered successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to register equipment.");
            return Problem(
                title: "Equipment registration failed.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}

// API input contract. Keeps external requests separate from domain entities.
public class RegisterEquipmentRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 2)]
    public string EquipmentCode { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Manufacturer { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public DateTime InstallationDate { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public string EquipmentType { get; set; } = string.Empty;

    // Pump-specific properties.
    public double? RatedFlowRate { get; set; }
    public double? RatedHead { get; set; }
    public double? OperatingSpeed { get; set; }

    // Shared power rating and motor-specific properties.
    public double? RatedPower { get; set; }
    public double? RatedVoltage { get; set; }
    public double? RatedCurrent { get; set; }
    public double? RatedSpeed { get; set; }
    public double? PowerFactor { get; set; }
}
