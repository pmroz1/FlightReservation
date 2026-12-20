using FlightReservation.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Flights.Queries.GetFlights;

public class GetFlightsQueryHandler(
    IApplicationDbContext context) : IRequestHandler<GetFlightsQuery, List<FlightListItemDto>>
{
    public async Task<List<FlightListItemDto>> Handle(GetFlightsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Flights
            .Include(f => f.OriginAirport)
            .Include(f => f.DestinationAirport)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.OriginCity))
            query = query.Where(f => f.OriginAirport.City.Contains(request.OriginCity));

        if (!string.IsNullOrWhiteSpace(request.DestinationCity))
            query = query.Where(f => f.DestinationAirport.City.Contains(request.DestinationCity));

        if (request.FromDate.HasValue)
            query = query.Where(f => f.DepartureTime >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(f => f.DepartureTime <= request.ToDate.Value);

        return await query
            .OrderBy(f => f.DepartureTime)
            .Select(f => new FlightListItemDto(
                f.Id,
                f.FlightNumber,
                f.OriginAirport.IcaoCode,
                f.OriginAirport.City,
                f.DestinationAirport.IcaoCode,
                f.DestinationAirport.City,
                f.DepartureTime,
                f.ArrivalTime,
                f.BasePrice,
                f.Status.ToString(),
                f.AvailableSeats))
            .ToListAsync(cancellationToken);
    }
}