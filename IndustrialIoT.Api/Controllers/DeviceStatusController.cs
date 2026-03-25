using IndustrialIoT.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IndustrialIoT.Api.Controllers;

[ApiController]
[Route("api/device-status")]
public class DeviceStatusController : ControllerBase
{
    private readonly ITelemetryRepository _telemetryRepository;

    public DeviceStatusController(ITelemetryRepository telemetryRepository)
    {
        _telemetryRepository = telemetryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var statuses = await _telemetryRepository.GetAllDeviceStatusAsync(cancellationToken);
        return Ok(statuses);
    }
}
