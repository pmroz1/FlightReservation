namespace FlightReservation.Domain.Entities;

public class Reservation
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid FlightId { get; private set; }
    public int SeatCount { get; private set; }
    public decimal TotalPrice { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    public User User { get; private set; } = null!;
    public Flight Flight { get; private set; } = null!;

    protected Reservation() { }

    public static Reservation Create(Guid userId, Guid flightId, int seatCount, decimal totalPrice)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));
        if (flightId == Guid.Empty)
            throw new ArgumentException("Flight ID is required.", nameof(flightId));
        if (seatCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(seatCount), "Seat count must be positive.");
        if (totalPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalPrice), "Total price must be positive.");

        return new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FlightId = flightId,
            SeatCount = seatCount,
            TotalPrice = totalPrice,
            Status = ReservationStatus.Confirmed,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Cancel(DateTime cancellationTime)
    {
        if (Status == ReservationStatus.Cancelled)
            throw new InvalidOperationException("Reservation is already cancelled.");
        if (Status == ReservationStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed reservation.");

        Status = ReservationStatus.Cancelled;
        CancelledAt = cancellationTime;
    }

    public void MarkAsCompleted()
    {
        Status = ReservationStatus.Completed;
    }

    public bool CanBeCancelled() => Status == ReservationStatus.Confirmed;
}

public enum ReservationStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2,
    Completed = 3
}