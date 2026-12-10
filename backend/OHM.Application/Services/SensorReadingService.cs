
using OHM.Application.Interfaces;
using OHM.Domain.Entities;

namespace OHM.Application.Services;

public class SensorReadingService
{
    private readonly ISensorRepository _sensorRepository;
    private readonly ISensorReadingRepository _readingRepository;

    public SensorReadingService(
        ISensorRepository sensorRepository,
        ISensorReadingRepository readingRepository)
    {
        _sensorRepository = sensorRepository;
        _readingRepository = readingRepository;
    }

    public async Task<Guid> RecordReadingAsync(
        Guid sensorId,
        double value,
        DateTime timestamp,
        CancellationToken cancellationToken = default)
    {
        var sensor = await _sensorRepository.GetByIdAsync(
            sensorId, cancellationToken);

        if (sensor is null)
            throw new KeyNotFoundException("Sensor was not found.");

        if (!sensor.IsActive)
            throw new InvalidOperationException("Sensor is inactive.");

        if (value < sensor.MeasurementRangeMin ||
            value > sensor.MeasurementRangeMax)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "Reading is outside the sensor measurement range.");
        }

        var reading = new SensorReading(sensorId, value, timestamp);

        await _readingRepository.AddAsync(reading, cancellationToken);

        return reading.Id;
    }

    public Task<IReadOnlyList<SensorReading>> GetRecentReadingsAsync(
        Guid sensorId,
        int count = 100,
        CancellationToken cancellationToken = default)
    {
        if (count < 1 || count > 1000)
            throw new ArgumentOutOfRangeException(
                nameof(count), "Count must be between 1 and 1000.");

        return _readingRepository.GetRecentBySensorIdAsync(
            sensorId, count, cancellationToken);
    }
}
