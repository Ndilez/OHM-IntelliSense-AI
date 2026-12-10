
using OHM.Domain.Entities;

namespace OHM.Application.Interfaces;

public interface ISensorRepository
{
    Task AddAsync(
        Sensor sensor,
        CancellationToken cancellationToken = default);

    Task<Sensor?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Sensor>> GetByEquipmentIdAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default);
}
