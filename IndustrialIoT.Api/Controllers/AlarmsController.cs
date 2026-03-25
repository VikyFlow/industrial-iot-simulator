using IndustrialIoT.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialIoT.Api.Controllers;

[ApiController]
[Route("api/alarms")]
public class AlarmsController : ControllerBase
{
    private readonly ITelemetryRepository _telemetryRepository;

    public AlarmsController(ITelemetryRepository telemetryRepository)
    {
        _telemetryRepository = telemetryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var alarms = await _telemetryRepository.GetAllAlarmsAsync(cancellationToken);
        return Ok(alarms);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken)
    {
        var activeAlarms = await _telemetryRepository.GetActiveAlarmsAsync(cancellationToken);
        return Ok(activeAlarms);
    }
}
