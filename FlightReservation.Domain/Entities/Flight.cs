namespace FlightReservation.Domain.Entities;

public class Flight
{
    public Guid Id { get; private set; }
    public string FlightNumber { get; private set; } = null!;
    public Guid OriginAirportId { get; private set; }
    public Guid DestinationAirportId { get; private set; }
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }
    public decimal BasePrice { get; private set; }
    public FlightStatus Status { get; private set; }
    public Guid AircraftId { get; private set; }
    public int AvailableSeats { get; private set; }

    public Airport OriginAirport { get; private set; } = null!;
    public Airport DestinationAirport { get; private set; } = null!;
    public Aircraft Aircraft { get; private set; } = null!;
    public List<Reservation> Reservations { get; private set; } = new();

    protected Flight() { }

    public static Flight Create(
        string flightNumber,
        Guid originAirportId,
        Guid destinationAirportId,
        DateTime departureTime,
        DateTime arrivalTime,
        decimal basePrice,
        Guid aircraftId,
        int availableSeats)
    {
        if (string.IsNullOrWhiteSpace(flightNumber))
            throw new ArgumentException("Flight number is required.", nameof(flightNumber));
        if (originAirportId == destinationAirportId)
            throw new InvalidOperationException("Origin and destination airports cannot be the same.");
        if (departureTime >= arrivalTime)
            throw new InvalidOperationException("Arrival time must be after departure time.");
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be positive.");
        if (availableSeats < 0)
            throw new ArgumentOutOfRangeException(nameof(availableSeats), "Available seats cannot be negative.");

        return new Flight
        {
            Id = Guid.NewGuid(),
            FlightNumber = flightNumber.ToUpperInvariant().Trim(),
            OriginAirportId = originAirportId,
            DestinationAirportId = destinationAirportId,
            DepartureTime = departureTime,
            ArrivalTime = arrivalTime,
            BasePrice = basePrice,
            Status = FlightStatus.Scheduled,
            AircraftId = aircraftId,
            AvailableSeats = availableSeats
        };
    }

    public void UpdateSchedule(DateTime departureTime, DateTime arrivalTime)
    {
        if (departureTime >= arrivalTime)
            throw new InvalidOperationException("Arrival time must be after departure time.");
        if (Status == FlightStatus.Departed)
            throw new InvalidOperationException("Cannot update schedule for a departed flight.");

        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
    }

    public void UpdatePrice(decimal basePrice)
    {
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be positive.");
        BasePrice = basePrice;
    }

    public void ReserveSeats(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Seat count must be positive.");
        if (AvailableSeats < count)
            throw new InvalidOperationException($"Not enough seats. Requested: {count}, Available: {AvailableSeats}.");
        if (Status == FlightStatus.Cancelled || Status == FlightStatus.Departed)
            throw new InvalidOperationException($"Cannot reserve seats on a {Status} flight.");

        AvailableSeats -= count;
    }

    public void ReleaseSeats(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Seat count must be positive.");
        AvailableSeats = Math.Min(AvailableSeats + count, 999); // cap to prevent overflow
    }

    public void Cancel()
    {
        Status = FlightStatus.Cancelled;
    }

    public void MarkAsDeparted()
    {
        Status = FlightStatus.Departed;
    }

    public bool IsBookable() => Status == FlightStatus.Scheduled && AvailableSeats > 0;
}

public enum FlightStatus
{
    Scheduled = 0,
    Boarding = 1,
    Departed = 2,
    Cancelled = 3,
    Delayed = 4
}