using IndustrialIoT.Application.Contracts;

namespace IndustrialIoT.Application.Services;

public interface ITelemetryIngestionService
{
    Task IngestAsync(TelemetryRequest request, CancellationToken cancellationToken = default);
}
