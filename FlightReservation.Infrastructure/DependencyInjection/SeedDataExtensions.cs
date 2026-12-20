using FlightReservation.Domain.Entities;
using FlightReservation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FlightReservation.Infrastructure.DependencyInjection;

public static class SeedDataExtensions
{
    public static async Task SeedAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await context.Airports.AnyAsync())
            return;

        var airports = new[]
        {
            Airport.Create("WAW", "Warsaw Chopin Airport", "Warsaw", "Poland", "Europe/Warsaw"),
            Airport.Create("KRK", "John Paul II International Airport Krakow-Balice", "Krakow", "Poland", "Europe/Warsaw"),
            Airport.Create("GDN", "Gdansk Lech Walesa Airport", "Gdansk", "Poland", "Europe/Warsaw"),
            Airport.Create("WRO", "Copernicus Airport Wroclaw", "Wroclaw", "Poland", "Europe/Warsaw"),
            Airport.Create("LTN", "London Luton Airport", "London", "United Kingdom", "Europe/London"),
            Airport.Create("CDG", "Paris Charles de Gaulle Airport", "Paris", "France", "Europe/Paris")
        };

        context.Airports.AddRange(airports);

        var aircrafts = new[]
        {
            Aircraft.Create("Airbus A320-200", 180),
            Aircraft.Create("Boeing 737-800", 189),
            Aircraft.Create("Embraer E190", 98)
        };

        context.Aircrafts.AddRange(aircrafts);

        await context.SaveChangesAsync();

        var admin = User.Create("admin@flightreservation.com", "AdminHash", "Admin", "User", UserRole.Admin);
        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}