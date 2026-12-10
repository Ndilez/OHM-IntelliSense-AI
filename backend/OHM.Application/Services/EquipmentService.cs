
using OHM.Application.Interfaces;
using OHM.Domain.Entities;

namespace OHM.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _repository;

    public EquipmentService(IEquipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> RegisterEquipmentAsync(
        IndustrialEquipment equipment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(equipment);

        await _repository.AddAsync(equipment, cancellationToken);

        return equipment.Id;
    }

    public Task<IndustrialEquipment?> GetEquipmentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<IndustrialEquipment>> GetAllEquipmentAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
