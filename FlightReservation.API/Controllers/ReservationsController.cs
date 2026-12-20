using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlightReservation.Application.Reservations.Commands.CancelReservation;
using FlightReservation.Application.Reservations.Commands.CreateReservation;
using FlightReservation.Application.Reservations.Queries.GetReservations;

namespace FlightReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController(ISender mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> CancelReservation(Guid id)
    {
        var command = new CancelReservationCommand(id);
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetReservations([FromQuery] bool? activeOnly)
    {
        var query = new GetReservationsQuery(activeOnly);
        var result = await mediator.Send(query);
        return Ok(result);
    }
}