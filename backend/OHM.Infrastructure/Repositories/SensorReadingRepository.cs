
using Microsoft.EntityFrameworkCore;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;
using OHM.Domain.Enums;
using OHM.Infrastructure.Persistence;

namespace OHM.Infrastructure.Repositories;

public class SensorReadingRepository : ISensorReadingRepository
{
    private readonly OHMDbContext _context;

    public SensorReadingRepository(OHMDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        SensorReading reading,
        CancellationToken cancellationToken = default)
    {
        await _context.SensorReadings.AddAsync(
            reading, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SensorReading>>
        GetRecentBySensorIdAsync(
            Guid sensorId,
            int count,
            CancellationToken cancellationToken = default)
    {
        return await _context.SensorReadings
            .AsNoTracking()
            .Where(r => r.SensorId == sensorId)
            .OrderByDescending(r => r.Timestamp)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SensorReading>>
        GetByEquipmentAndTimeRangeAsync(
            Guid equipmentId,
            DateTime startTime,
            DateTime endTime,
            CancellationToken cancellationToken = default)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID is required.");

        if (startTime >= endTime)
            throw new ArgumentException(
                "Start time must be earlier than end time.");

        return await _context.SensorReadings
            .AsNoTracking()
            .Where(r =>
                r.Timestamp >= startTime &&
                r.Timestamp <= endTime &&
                _context.Sensors.Any(s =>
                    s.Id == r.SensorId &&
                    s.EquipmentId == equipmentId &&
                    s.IsActive &&
                    (s.Type == SensorType.Vibration ||
                     s.Type == SensorType.Temperature ||
                     s.Type == SensorType.Pressure)))
            .OrderBy(r => r.Timestamp)
            .ToListAsync(cancellationToken);
    }
}
