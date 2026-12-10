
using System.Net.Http.Json;
using System.Text.Json;
using OHM.Application.DTOs;
using OHM.Application.Interfaces;

namespace OHM.Infrastructure.AI;

public class AnomalyDetectionClient : IAnomalyDetectionClient
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AnomalyDetectionClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AnomalyPredictionResponse> PredictAsync(
        AnomalyPredictionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Readings.Count == 0)
        {
            throw new ArgumentException(
                "At least one sensor reading is required.");
        }

        using var response = await _httpClient.PostAsJsonAsync(
            "api/ml/predict",
            request,
            JsonOptions,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"AI engine returned HTTP {(int)response.StatusCode}: " +
                errorContent,
                null,
                response.StatusCode);
        }

        var result = await response.Content.ReadFromJsonAsync<
            AnomalyPredictionResponse>(
                JsonOptions,
                cancellationToken);

        return result ?? throw new InvalidOperationException(
            "The AI engine returned an empty response.");
    }
}
