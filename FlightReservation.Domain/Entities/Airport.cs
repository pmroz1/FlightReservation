namespace FlightReservation.Domain.Entities;

public class Airport
{
    public Guid Id { get; private set; }
    public string IcaoCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string TimeZone { get; private set; } = null!;

    protected Airport() { }

    public static Airport Create(string icaoCode, string name, string city, string country, string timeZone)
    {
        if (string.IsNullOrWhiteSpace(icaoCode) || icaoCode.Length != 4)
            throw new ArgumentException("ICAO code must be exactly 4 characters.", nameof(icaoCode));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City is required.", nameof(city));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country is required.", nameof(country));

        return new Airport
        {
            Id = Guid.NewGuid(),
            IcaoCode = icaoCode.ToUpperInvariant().Trim(),
            Name = name.Trim(),
            City = city.Trim(),
            Country = country.Trim(),
            TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "UTC" : timeZone.Trim()
        };
    }
}