using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Flights.Commands.CancelFlight;

public class CancelFlightCommandHandler(
    IApplicationDbContext context) : IRequestHandler<CancelFlightCommand, bool>
{
    public async Task<bool> Handle(CancelFlightCommand request, CancellationToken cancellationToken)
    {
        var flight = await context.Flights
            .Include(f => f.Reservations)
            .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

        if (flight is null)
            throw new KeyNotFoundException($"Flight with ID {request.Id} not found.");

        if (flight.Status == Domain.Entities.FlightStatus.Departed)
            throw new InvalidOperationException("Cannot cancel a departed flight.");

        foreach (var reservation in flight.Reservations.Where(r => r.Status == Domain.Entities.ReservationStatus.Confirmed))
        {
            reservation.Cancel(DateTime.UtcNow);
        }

        flight.Cancel();
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}