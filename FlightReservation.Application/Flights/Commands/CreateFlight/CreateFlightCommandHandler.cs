using FlightReservation.Application.Common;
using FlightReservation.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Flights.Commands.CreateFlight;

public class CreateFlightCommandHandler(
    IApplicationDbContext context) : IRequestHandler<CreateFlightCommand, FlightDto>
{
    public async Task<FlightDto> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {
        var aircraftExists = await context.Aircrafts.AnyAsync(a => a.Id == request.AircraftId, cancellationToken);
        if (!aircraftExists)
            throw new InvalidOperationException("Aircraft not found.");

        var originExists = await context.Airports.AnyAsync(a => a.Id == request.OriginAirportId, cancellationToken);
        if (!originExists)
            throw new InvalidOperationException("Origin airport not found.");

        var destinationExists = await context.Airports.AnyAsync(a => a.Id == request.DestinationAirportId, cancellationToken);
        if (!destinationExists)
            throw new InvalidOperationException("Destination airport not found.");

        var flight = Flight.Create(
            request.FlightNumber,
            request.OriginAirportId,
            request.DestinationAirportId,
            request.DepartureTime,
            request.ArrivalTime,
            request.BasePrice,
            request.AircraftId,
            request.AvailableSeats);

        context.Flights.Add(flight);
        await context.SaveChangesAsync(cancellationToken);

        var origin = await context.Airports.FindAsync(new object[] { request.OriginAirportId }, cancellationToken);
        var destination = await context.Airports.FindAsync(new object[] { request.DestinationAirportId }, cancellationToken);

        return new FlightDto(
            flight.Id,
            flight.FlightNumber,
            flight.OriginAirportId,
            origin?.City ?? string.Empty,
            flight.DestinationAirportId,
            destination?.City ?? string.Empty,
            flight.DepartureTime,
            flight.ArrivalTime,
            flight.BasePrice,
            flight.Status.ToString(),
            flight.AvailableSeats);
    }
}