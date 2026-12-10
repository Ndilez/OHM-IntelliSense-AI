
using Microsoft.EntityFrameworkCore;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;
using OHM.Infrastructure.Persistence;

namespace OHM.Infrastructure.Repositories;

public class AnomalyAssessmentRepository
    : IAnomalyAssessmentRepository
{
    private readonly OHMDbContext _context;

    public AnomalyAssessmentRepository(OHMDbContext context)
    {
        _context = context;
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<AnomalyAssessment> assessments,
        CancellationToken cancellationToken = default)
    {
        if (assessments == null || assessments.Count == 0)
            return;

        await _context.AnomalyAssessments.AddRangeAsync(
            assessments,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AnomalyAssessment>>
        GetByEquipmentIdAsync(
            Guid equipmentId,
            int count = 100,
            CancellationToken cancellationToken = default)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID is required.");

        if (count < 1 || count > 1000)
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Count must be between 1 and 1000.");

        return await _context.AnomalyAssessments
            .AsNoTracking()
            .Where(a => a.EquipmentId == equipmentId)
            .OrderByDescending(a => a.AssessmentTimestamp)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}
