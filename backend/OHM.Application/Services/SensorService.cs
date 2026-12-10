
using OHM.Application.Interfaces;
using OHM.Domain.Entities;

namespace OHM.Application.Services;

public class SensorService
{
    private readonly ISensorRepository _repository;

    public SensorService(ISensorRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> RegisterSensorAsync(
        Sensor sensor,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sensor);

        await _repository.AddAsync(sensor, cancellationToken);

        return sensor.Id;
    }

    public Task<Sensor?> GetSensorAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<Sensor>> GetSensorsByEquipmentAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByEquipmentIdAsync(
            equipmentId, cancellationToken);
    }
}
