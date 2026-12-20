using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlightReservation.Application.Flights.Commands.CancelFlight;
using FlightReservation.Application.Flights.Commands.CreateFlight;
using FlightReservation.Application.Flights.Queries.GetFlightById;
using FlightReservation.Application.Flights.Queries.GetFlights;

namespace FlightReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetFlights(
        [FromQuery] string? originCity,
        [FromQuery] string? destinationCity,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var query = new GetFlightsQuery(originCity, destinationCity, fromDate, toDate);
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetFlightById(Guid id)
    {
        var query = new GetFlightByIdQuery(id);
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateFlight([FromBody] CreateFlightCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelFlight(Guid id)
    {
        var command = new CancelFlightCommand(id);
        var result = await mediator.Send(command);
        return Ok(result);
    }
}