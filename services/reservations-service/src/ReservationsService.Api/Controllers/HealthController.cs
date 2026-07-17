using Microsoft.AspNetCore.Mvc;

namespace ReservationsService.Api.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet("/health")]
    public IActionResult Get() => Ok(new { service = "reservations-service", status = "ok" });
}
