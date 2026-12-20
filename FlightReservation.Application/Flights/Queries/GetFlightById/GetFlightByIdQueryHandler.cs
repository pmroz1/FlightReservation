using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Flights.Queries.GetFlightById;

public class GetFlightByIdQueryHandler(
    IApplicationDbContext context) : IRequestHandler<GetFlightByIdQuery, FlightDetailDto>
{
    public async Task<FlightDetailDto> Handle(GetFlightByIdQuery request, CancellationToken cancellationToken)
    {
        var flight = await context.Flights
            .Include(f => f.OriginAirport)
            .Include(f => f.DestinationAirport)
            .Include(f => f.Aircraft)
            .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

        if (flight is null)
            throw new KeyNotFoundException($"Flight with ID {request.Id} not found.");

        return new FlightDetailDto(
            flight.Id,
            flight.FlightNumber,
            flight.OriginAirport.IcaoCode,
            flight.OriginAirport.City,
            flight.OriginAirport.Country,
            flight.DestinationAirport.IcaoCode,
            flight.DestinationAirport.City,
            flight.DestinationAirport.Country,
            flight.DepartureTime,
            flight.ArrivalTime,
            flight.BasePrice,
            flight.Status.ToString(),
            flight.AvailableSeats,
            flight.Aircraft.Model);
    }
}