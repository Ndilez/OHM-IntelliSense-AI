
using OHM.Domain.Entities;

namespace OHM.Application.Interfaces;

public interface IAnomalyAssessmentRepository
{
    Task AddRangeAsync(
        IReadOnlyCollection<AnomalyAssessment> assessments,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AnomalyAssessment>> GetByEquipmentIdAsync(
        Guid equipmentId,
        int count = 100,
        CancellationToken cancellationToken = default);
}
