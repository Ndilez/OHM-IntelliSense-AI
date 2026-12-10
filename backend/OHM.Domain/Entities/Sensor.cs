
using OHM.Domain.Enums;

namespace OHM.Domain.Entities;

public class Sensor
{
    public Guid Id { get; private set; }
    public Guid EquipmentId { get; private set; }
    public string SensorCode { get; private set; }
    public SensorType Type { get; private set; }
    public string Unit { get; private set; }
    public double MeasurementRangeMin { get; private set; }
    public double MeasurementRangeMax { get; private set; }
    public bool IsActive { get; private set; }

    protected Sensor()
    {
        SensorCode = string.Empty;
        Unit = string.Empty;
    }

    public Sensor(
        Guid equipmentId,
        string sensorCode,
        SensorType type,
        string unit,
        double measurementRangeMin,
        double measurementRangeMax)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID is required.");

        if (string.IsNullOrWhiteSpace(sensorCode))
            throw new ArgumentException("Sensor code is required.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Measurement unit is required.");

        if (measurementRangeMax <= measurementRangeMin)
            throw new ArgumentException("Invalid measurement range.");

        Id = Guid.NewGuid();
        EquipmentId = equipmentId;
        SensorCode = sensorCode;
        Type = type;
        Unit = unit;
        MeasurementRangeMin = measurementRangeMin;
        MeasurementRangeMax = measurementRangeMax;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
}
