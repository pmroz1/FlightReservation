using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Reservations.Commands.CancelReservation;

public class CancelReservationCommandHandler(
    IApplicationDbContext context,
    ICurrentUser currentUser) : IRequestHandler<CancelReservationCommand, bool>
{
    public async Task<bool> Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await context.Reservations
            .Include(r => r.Flight)
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.UserId == currentUser.UserId, cancellationToken);

        if (reservation is null)
            throw new KeyNotFoundException("Reservation not found or does not belong to you.");

        if (!reservation.CanBeCancelled())
            throw new InvalidOperationException($"Cannot cancel reservation with status {reservation.Status}.");

        reservation.Cancel(DateTime.UtcNow);
        reservation.Flight.ReleaseSeats(reservation.SeatCount);

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}