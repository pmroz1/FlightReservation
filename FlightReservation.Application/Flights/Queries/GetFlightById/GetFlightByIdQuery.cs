using MediatR;

namespace FlightReservation.Application.Flights.Queries.GetFlightById;

public record GetFlightByIdQuery(Guid Id) : IRequest<FlightDetailDto>;

public record FlightDetailDto(
    Guid Id,
    string FlightNumber,
    string OriginCode,
    string OriginCity,
    string OriginCountry,
    string DestinationCode,
    string DestinationCity,
    string DestinationCountry,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal BasePrice,
    string Status,
    int AvailableSeats,
    string AircraftModel);