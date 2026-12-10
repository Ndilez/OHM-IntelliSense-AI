
using OHM.Domain.Entities;

namespace OHM.Application.Interfaces;

public interface ISensorReadingRepository
{
    Task AddAsync(
        SensorReading reading,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SensorReading>> GetRecentBySensorIdAsync(
        Guid sensorId,
        int count,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SensorReading>> GetByEquipmentAndTimeRangeAsync(
      Guid equipmentId,
      DateTime startTime,
      DateTime endTime,
      CancellationToken cancellationToken = default);
}
