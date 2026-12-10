
using Microsoft.EntityFrameworkCore;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;
using OHM.Infrastructure.Persistence;

namespace OHM.Infrastructure.Repositories;

public class SensorRepository : ISensorRepository
{
    private readonly OHMDbContext _context;

    public SensorRepository(OHMDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Sensor sensor,
        CancellationToken cancellationToken = default)
    {
        await _context.Sensors.AddAsync(sensor, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<Sensor?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Sensors
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Sensor>> GetByEquipmentIdAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Sensors
            .AsNoTracking()
            .Where(s => s.EquipmentId == equipmentId)
            .OrderBy(s => s.SensorCode)
            .ToListAsync(cancellationToken);
    }
}
