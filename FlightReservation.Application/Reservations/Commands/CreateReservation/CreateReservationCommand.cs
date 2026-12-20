using MediatR;

namespace FlightReservation.Application.Reservations.Commands.CreateReservation;

public record CreateReservationCommand(
    Guid FlightId,
    int SeatCount) : IRequest<ReservationDto>;

public record ReservationDto(
    Guid Id,
    Guid FlightId,
    string FlightNumber,
    int SeatCount,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt);