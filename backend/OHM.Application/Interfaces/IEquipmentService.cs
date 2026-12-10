using OHM.Domain.Entities;

namespace OHM.Application.Interfaces;

public interface IEquipmentService
{
    Task<Guid> RegisterEquipmentAsync(
        IndustrialEquipment equipment,
        CancellationToken cancellationToken = default);

    Task<IndustrialEquipment?> GetEquipmentAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IndustrialEquipment>> GetAllEquipmentAsync(
        CancellationToken cancellationToken = default);
}
