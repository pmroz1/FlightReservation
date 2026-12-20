using MediatR;

namespace FlightReservation.Application.Flights.Queries.GetFlights;

public record GetFlightsQuery(
    string? OriginCity = null,
    string? DestinationCity = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null) : IRequest<List<FlightListItemDto>>;

public record FlightListItemDto(
    Guid Id,
    string FlightNumber,
    string OriginCode,
    string OriginCity,
    string DestinationCode,
    string DestinationCity,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal BasePrice,
    string Status,
    int AvailableSeats);