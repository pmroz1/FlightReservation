using FlightReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Common;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Airport> Airports { get; }
    DbSet<Aircraft> Aircrafts { get; }
    DbSet<Flight> Flights { get; }
    DbSet<Reservation> Reservations { get; }

    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}