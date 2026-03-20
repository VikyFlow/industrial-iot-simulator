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
}