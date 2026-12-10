
using OHM.Application.DTOs;
using OHM.Application.Interfaces;
using OHM.Domain.Entities;
using OHM.Domain.Enums;

namespace OHM.Application.Services;

public class AnomalyAnalysisService
{
    private const string ModelName = "IsolationForest-Pump-v1";

    private readonly ISensorRepository _sensorRepository;
    private readonly ISensorReadingRepository _readingRepository;
    private readonly IAnomalyDetectionClient _aiClient;
    private readonly IAnomalyAssessmentRepository _assessmentRepository;

    public AnomalyAnalysisService(
        ISensorRepository sensorRepository,
        ISensorReadingRepository readingRepository,
        IAnomalyDetectionClient aiClient,
        IAnomalyAssessmentRepository assessmentRepository)
    {
        _sensorRepository = sensorRepository;
        _readingRepository = readingRepository;
        _aiClient = aiClient;
        _assessmentRepository = assessmentRepository;
    }

    public async Task<int> AnalyzeEquipmentAsync(
        Guid equipmentId,
        DateTime startTime,
        DateTime endTime,
        TimeSpan maxTimestampDifference,
        CancellationToken cancellationToken = default)
    {
        if (equipmentId == Guid.Empty)
            throw new ArgumentException("Equipment ID is required.");

        if (startTime >= endTime)
            throw new ArgumentException(
                "Start time must be earlier than end time.");

        if (maxTimestampDifference <= TimeSpan.Zero)
            throw new ArgumentException(
                "Timestamp tolerance must be greater than zero.");

        // Retrieve active sensors belonging to this equipment.
        var sensors = await _sensorRepository.GetByEquipmentIdAsync(
            equipmentId, cancellationToken);

        var activeSensors = sensors
            .Where(s => s.IsActive)
            .ToList();

        var vibrationSensor = GetRequiredSensor(
            activeSensors, SensorType.Vibration);

        var temperatureSensor = GetRequiredSensor(
            activeSensors, SensorType.Temperature);

        var pressureSensor = GetRequiredSensor(
            activeSensors, SensorType.Pressure);

        // Retrieve readings for the selected equipment and time range.
        var readings = await _readingRepository
            .GetByEquipmentAndTimeRangeAsync(
                equipmentId,
                startTime,
                endTime,
                cancellationToken);

        var vibrationReadings = readings
            .Where(r => r.SensorId == vibrationSensor.Id)
            .OrderBy(r => r.Timestamp)
            .ToList();

        var temperatureReadings = readings
            .Where(r => r.SensorId == temperatureSensor.Id)
            .ToList();

        var pressureReadings = readings
            .Where(r => r.SensorId == pressureSensor.Id)
            .ToList();

        var usedTemperatureIds = new HashSet<Guid>();
        var usedPressureIds = new HashSet<Guid>();

        var matchedMeasurements =
            new List<(DateTime Timestamp, double Vibration,
                double Temperature, double Pressure)>();

        // Match the nearest temperature and pressure readings
        // to each vibration reading without reusing readings.
        foreach (var vibration in vibrationReadings)
        {
            var temperature = FindNearestReading(
                temperatureReadings,
                vibration.Timestamp,
                maxTimestampDifference,
                usedTemperatureIds);

            if (temperature is null)
                continue;

            var pressure = FindNearestReading(
                pressureReadings,
                vibration.Timestamp,
                maxTimestampDifference,
                usedPressureIds);

            if (pressure is null)
                continue;

            usedTemperatureIds.Add(temperature.Id);
            usedPressureIds.Add(pressure.Id);

            matchedMeasurements.Add((
                vibration.Timestamp,
                vibration.Value,
                temperature.Value,
                pressure.Value));
        }

        // No complete measurement groups means no AI assessment.
        if (matchedMeasurements.Count == 0)
            return 0;

        // Prepare Python model input in the required feature order:
        // vibration, temperature, pressure.
        var request = new AnomalyPredictionRequest
        {
            Readings = matchedMeasurements
                .Select(m => new List<double>
                {
                    m.Vibration,
                    m.Temperature,
                    m.Pressure
                })
                .ToList()
        };

        var response = await _aiClient.PredictAsync(
            request, cancellationToken);

        if (response.Predictions.Count != matchedMeasurements.Count)
            throw new InvalidOperationException(
                "AI prediction count does not match the input count.");

        var assessments = new List<AnomalyAssessment>();

        for (int i = 0; i < matchedMeasurements.Count; i++)
        {
            var measurement = matchedMeasurements[i];
            var prediction = response.Predictions[i];

            var explanation = prediction.IsAnomaly
                ? "Isolation Forest flagged this measurement pattern as unusual."
                : "No anomaly detected by the configured Isolation Forest model.";

            assessments.Add(new AnomalyAssessment(
                equipmentId,
                measurement.Timestamp,
                measurement.Vibration,
                measurement.Temperature,
                measurement.Pressure,
                prediction.AnomalyScore,
                prediction.IsAnomaly,
                ModelName,
                explanation));
        }

        // Persist all assessments in one database operation.
        await _assessmentRepository.AddRangeAsync(
            assessments, cancellationToken);

        return assessments.Count;
    }

    private static Sensor GetRequiredSensor(
        IReadOnlyCollection<Sensor> sensors,
        SensorType type)
    {
        var matchingSensors = sensors
            .Where(s => s.Type == type)
            .ToList();

        if (matchingSensors.Count == 0)
            throw new InvalidOperationException(
                $"An active {type} sensor is required.");

        if (matchingSensors.Count > 1)
            throw new InvalidOperationException(
                $"Multiple active {type} sensors found. " +
                "This initial analysis service requires one sensor per type.");

        return matchingSensors[0];
    }

    private static SensorReading? FindNearestReading(
        IReadOnlyCollection<SensorReading> readings,
        DateTime targetTimestamp,
        TimeSpan tolerance,
        HashSet<Guid> usedReadingIds)
    {
        return readings
            .Where(r =>
                !usedReadingIds.Contains(r.Id) &&
                (r.Timestamp - targetTimestamp).Duration() <= tolerance)
            .OrderBy(r =>
                (r.Timestamp - targetTimestamp).Duration())
            .FirstOrDefault();
    }
}
