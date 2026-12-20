using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Reservations.Queries.GetReservations;

public class GetReservationsQueryHandler(
    IApplicationDbContext context,
    ICurrentUser currentUser) : IRequestHandler<GetReservationsQuery, List<ReservationListItemDto>>
{
    public async Task<List<ReservationListItemDto>> Handle(GetReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Reservations
            .Include(r => r.Flight).ThenInclude(f => f.OriginAirport)
            .Include(r => r.Flight).ThenInclude(f => f.DestinationAirport)
            .Where(r => r.UserId == currentUser.UserId);

        if (request.ActiveOnly == true)
            query = query.Where(r => r.Status == Domain.Entities.ReservationStatus.Confirmed);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReservationListItemDto(
                r.Id,
                r.Flight.FlightNumber,
                r.Flight.OriginAirport.IcaoCode,
                r.Flight.DestinationAirport.IcaoCode,
                r.Flight.DepartureTime,
                r.SeatCount,
                r.TotalPrice,
                r.Status.ToString(),
                r.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}