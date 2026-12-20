using MediatR;

namespace FlightReservation.Application.Reservations.Queries.GetReservations;

public record GetReservationsQuery(bool? ActiveOnly = null) : IRequest<List<ReservationListItemDto>>;

public record ReservationListItemDto(
    Guid Id,
    string FlightNumber,
    string OriginCode,
    string DestinationCode,
    DateTime DepartureTime,
    int SeatCount,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt);