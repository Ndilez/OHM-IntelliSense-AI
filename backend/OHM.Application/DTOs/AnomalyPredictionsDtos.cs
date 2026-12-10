
using System.Text.Json.Serialization;

namespace OHM.Application.DTOs;

public class AnomalyPredictionRequest
{
    [JsonPropertyName("readings")]
    public List<List<double>> Readings { get; set; } = new();
}

public class AnomalyPredictionResponse
{
    [JsonPropertyName("predictions")]
    public List<AnomalyPredictionItem> Predictions { get; set; } = new();

    [JsonPropertyName("total_readings")]
    public int TotalReadings { get; set; }

    [JsonPropertyName("anomalies_detected")]
    public int AnomaliesDetected { get; set; }
}

public class AnomalyPredictionItem
{
    [JsonPropertyName("is_anomaly")]
    public bool IsAnomaly { get; set; }

    [JsonPropertyName("anomaly_score")]
    public double AnomalyScore { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}
