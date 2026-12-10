
using OHM.Domain.Enums;

namespace OHM.Domain.Entities;

public class AnomalyAssessment
{
    public Guid Id { get; private set; }

    public Guid EquipmentId { get; private set; }

    public DateTime AssessmentTimestamp { get; private set; }

    public double Vibration { get; private set; }

    public double Temperature { get; private set; }

    public double Pressure { get; private set; }

    public double AnomalyScore { get; private set; }

    public bool IsAnomaly { get; private set; }

    public AnomalyStatus Status { get; private set; }

    public string ModelName { get; private set; }

    public string Explanation { get; private set; }

    protected AnomalyAssessment()
    {
        ModelName = string.Empty;
        Explanation = string.Empty;
    }

    public AnomalyAssessment(
        Guid equipmentId,
        DateTime assessmentTimestamp,
        double vibration,
        double temperature,
        double pressure,
        double anomalyScore,
        bool isAnomaly,
        string modelName,
        string explanation)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID is required.");

        if (assessmentTimestamp == default)
            throw new ArgumentException("Assessment timestamp is required.");

        if (!double.IsFinite(vibration) ||
            !double.IsFinite(temperature) ||
            !double.IsFinite(pressure) ||
            !double.IsFinite(anomalyScore))
        {
            throw new ArgumentException(
                "Assessment measurements and score must be finite.");
        }

        if (string.IsNullOrWhiteSpace(modelName))
            throw new ArgumentException("Model name is required.");

        if (string.IsNullOrWhiteSpace(explanation))
            throw new ArgumentException("Explanation is required.");

        Id = Guid.NewGuid();
        EquipmentId = equipmentId;
        AssessmentTimestamp = assessmentTimestamp;
        Vibration = vibration;
        Temperature = temperature;
        Pressure = pressure;
        AnomalyScore = anomalyScore;
        IsAnomaly = isAnomaly;
        Status = isAnomaly ? AnomalyStatus.Anomaly : AnomalyStatus.Normal;
        ModelName = modelName;
        Explanation = explanation;
    }
}
