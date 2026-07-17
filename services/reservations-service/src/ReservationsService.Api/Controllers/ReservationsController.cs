using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationsService.Api.Dtos;
using ReservationsService.Api.Exceptions;
using ReservationsService.Api.Services;

namespace ReservationsService.Api.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest request, CancellationToken ct)
    {
        var response = await reservationService.CreateReservationAsync(GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var response = await reservationService.GetByIdAsync(id, GetUserId(), GetRole(), ct);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var response = await reservationService.ListAsync(GetUserId(), GetRole(), ct);
        return Ok(response);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var response = await reservationService.CancelAsync(id, GetUserId(), GetRole(), ct);
        return Ok(response);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirst("sub")?.Value
            ?? throw new ValidationException("Token sin claim 'sub'");
        return Guid.Parse(sub);
    }

    private string GetRole() =>
        User.FindFirst("role")?.Value
            ?? throw new ValidationException("Token sin claim 'role'");
}
