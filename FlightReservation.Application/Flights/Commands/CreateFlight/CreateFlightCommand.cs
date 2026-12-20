using MediatR;

namespace FlightReservation.Application.Flights.Commands.CreateFlight;

public record CreateFlightCommand(
    string FlightNumber,
    Guid OriginAirportId,
    Guid DestinationAirportId,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal BasePrice,
    Guid AircraftId,
    int AvailableSeats) : IRequest<FlightDto>;

public record FlightDto(
    Guid Id,
    string FlightNumber,
    Guid OriginAirportId,
    string OriginCity,
    Guid DestinationAirportId,
    string DestinationCity,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal BasePrice,
    string Status,
    int AvailableSeats);