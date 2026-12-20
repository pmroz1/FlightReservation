using MediatR;

namespace FlightReservation.Application.Reservations.Commands.CancelReservation;

public record CancelReservationCommand(Guid Id) : IRequest<bool>;