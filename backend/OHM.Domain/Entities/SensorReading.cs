
namespace OHM.Domain.Entities;

public class SensorReading
{
    public Guid Id { get; private set; }
    public Guid SensorId { get; private set; }
    public double Value { get; private set; }
    public DateTime Timestamp { get; private set; }

    protected SensorReading()
    {
    }

    public SensorReading(Guid sensorId, double value, DateTime timestamp)
    {
        if (sensorId == Guid.Empty)
            throw new ArgumentException("Sensor ID is required.");

        if (!double.IsFinite(value))
            throw new ArgumentException("Sensor value must be finite.");

        if (timestamp == default)
            throw new ArgumentException("A valid timestamp is required.");

        Id = Guid.NewGuid();
        SensorId = sensorId;
        Value = value;
        Timestamp = timestamp;
    }
}
