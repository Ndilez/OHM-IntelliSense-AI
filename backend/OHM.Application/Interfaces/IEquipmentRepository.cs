
using OHM.Domain.Entities;

namespace OHM.Application.Interfaces;

public interface IEquipmentRepository
{
    Task AddAsync(
        IndustrialEquipment equipment,
        CancellationToken cancellationToken = default);

    Task<IndustrialEquipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IndustrialEquipment>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
