namespace FlightReservation.Domain.Entities;

public class Aircraft
{
    public Guid Id { get; private set; }
    public string Model { get; private set; } = null!;
    public int TotalSeats { get; private set; }
    public int AvailableSeats { get; private set; }

    protected Aircraft() { }

    public static Aircraft Create(string model, int totalSeats)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.", nameof(model));
        if (totalSeats <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalSeats), "Total seats must be positive.");

        return new Aircraft
        {
            Id = Guid.NewGuid(),
            Model = model.Trim(),
            TotalSeats = totalSeats,
            AvailableSeats = totalSeats
        };
    }

    public void UpdateAvailableSeats(int availableSeats)
    {
        if (availableSeats < 0 || availableSeats > TotalSeats)
            throw new ArgumentOutOfRangeException(nameof(availableSeats), $"Available seats must be between 0 and {TotalSeats}.");
        AvailableSeats = availableSeats;
    }

    public void DecreaseAvailableSeats(int count = 1)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be positive.");
        if (AvailableSeats < count)
            throw new InvalidOperationException($"Not enough seats available. Requested: {count}, Available: {AvailableSeats}.");
        AvailableSeats -= count;
    }

    public void IncreaseAvailableSeats(int count = 1)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be positive.");
        if (AvailableSeats + count > TotalSeats)
            throw new InvalidOperationException($"Cannot exceed total seats. Current: {AvailableSeats}, Adding: {count}, Total: {TotalSeats}.");
        AvailableSeats += count;
    }
}