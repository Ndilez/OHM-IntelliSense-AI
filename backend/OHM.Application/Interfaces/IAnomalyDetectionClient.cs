
using OHM.Application.DTOs;

namespace OHM.Application.Interfaces;

public interface IAnomalyDetectionClient
{
    Task<AnomalyPredictionResponse> PredictAsync(
        AnomalyPredictionRequest request,
        CancellationToken cancellationToken = default);
}
