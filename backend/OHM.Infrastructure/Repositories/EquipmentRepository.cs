
using Microsoft.EntityFrameworkCore;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;
using OHM.Infrastructure.Persistence;

namespace OHM.Infrastructure.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly OHMDbContext _context;

    public EquipmentRepository(OHMDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        IndustrialEquipment equipment,
        CancellationToken cancellationToken = default)
    {
        await _context.Equipment.AddAsync(equipment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IndustrialEquipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Equipment
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<IndustrialEquipment>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Equipment
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
