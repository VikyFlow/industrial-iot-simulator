using IndustrialIoT.Application.Contracts;
using IndustrialIoT.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialIoT.Api.Controllers;

[ApiController]
// Base route: "api/telemetry" (because class name is TelemetryController)
[Route("api/[controller]")]
public class TelemetryController : ControllerBase
{
    // Service used for write operations (POST flow)
    private readonly ITelemetryIngestionService _telemetryIngestionService;

    // Repository used for read operations (GET flow)
    private readonly ITelemetryRepository _telemetryRepository;

    // Dependencies are injected by ASP.NET at runtime (Dependency Injection)
    public TelemetryController(
        ITelemetryIngestionService telemetryIngestionService,
        ITelemetryRepository telemetryRepository)
    {
        _telemetryIngestionService = telemetryIngestionService;
        _telemetryRepository = telemetryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        // Retrieve all stored telemetry records from the repository
        // The controller does not know how data is stored (in-memory, DB, etc.)
        var telemetryRecords = await _telemetryRepository.GetAllAsync(cancellationToken);
        // Return HTTP 200 with JSON body containing the telemetry list
        return Ok(telemetryRecords);
    }

    [HttpGet("last")]   // GET /api/telemetry/last
    public async Task<IActionResult> GetLast(CancellationToken cancellationToken)
    {
       var lasttelemetryRecord = await _telemetryRepository.GetLastAsync(cancellationToken);
       return Ok(lasttelemetryRecord);
    }

    [HttpGet("{deviceId:guid}/last")]
    public async Task<IActionResult> GetLastByDevice(Guid deviceId, CancellationToken cancellationToken)
    {
        var telemetryRecord = await _telemetryRepository.GetLastByDeviceAsync(deviceId, cancellationToken);

        if (telemetryRecord is null)
        {
            return NotFound();
        }

        return Ok(telemetryRecord);
    }

    [HttpPost]
    public async Task<IActionResult> Post(
        // Bind incoming JSON body to TelemetryRequest object
        [FromBody] TelemetryRequest request,
        CancellationToken cancellationToken)
    {
        // Delegate the ingestion logic to the application service
        // The controller does NOT handle business logic directly
        await _telemetryIngestionService.IngestAsync(request, cancellationToken);

        // Return HTTP 200 with a simple confirmation message
        return Ok(new { Message = "Telemetry received successfully." });
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(CancellationToken cancellationToken)
    {
        await _telemetryRepository.ClearAllAsync(cancellationToken);
        return Ok(new { Message = "Telemetry history and current device status cleared successfully." });
    }
}
