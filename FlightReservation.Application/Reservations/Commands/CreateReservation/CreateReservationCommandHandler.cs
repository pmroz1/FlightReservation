using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Reservations.Commands.CreateReservation;

public class CreateReservationCommandHandler(
    IApplicationDbContext context,
    ICurrentUser currentUser) : IRequestHandler<CreateReservationCommand, ReservationDto>
{
    public async Task<ReservationDto> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var flight = await context.Flights
            .Include(f => f.Reservations)
            .FirstOrDefaultAsync(f => f.Id == request.FlightId, cancellationToken);

        if (flight is null)
            throw new KeyNotFoundException($"Flight with ID {request.FlightId} not found.");

        if (!flight.IsBookable())
            throw new InvalidOperationException("Flight is not bookable.");

        flight.ReserveSeats(request.SeatCount);

        var totalPrice = flight.BasePrice * request.SeatCount;

        var reservation = Domain.Entities.Reservation.Create(
            currentUser.UserId,
            flight.Id,
            request.SeatCount,
            totalPrice);

        context.Reservations.Add(reservation);
        await context.SaveChangesAsync(cancellationToken);

        return new ReservationDto(
            reservation.Id,
            reservation.FlightId,
            flight.FlightNumber,
            reservation.SeatCount,
            reservation.TotalPrice,
            reservation.Status.ToString(),
            reservation.CreatedAt);
    }
}