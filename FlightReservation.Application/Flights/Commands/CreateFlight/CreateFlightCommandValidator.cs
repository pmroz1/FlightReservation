using FluentValidation;

namespace FlightReservation.Application.Flights.Commands.CreateFlight;

public class CreateFlightCommandValidator : AbstractValidator<CreateFlightCommand>
{
    public CreateFlightCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FlightNumber)
            .NotEmpty().WithMessage("Flight number is required.")
            .Matches(@"^[A-Z]{2}\d{3,4}$").WithMessage("Flight number must be in format XX1234.");

        RuleFor(x => x.OriginAirportId)
            .NotEmpty().WithMessage("Origin airport is required.");

        RuleFor(x => x.DestinationAirportId)
            .NotEmpty().WithMessage("Destination airport is required.")
            .NotEqual(x => x.OriginAirportId).WithMessage("Origin and destination cannot be the same.");

        RuleFor(x => x.DepartureTime)
            .NotEmpty().WithMessage("Departure time is required.")
            .GreaterThan(DateTime.UtcNow).WithMessage("Departure time must be in the future.");

        RuleFor(x => x.ArrivalTime)
            .NotEmpty().WithMessage("Arrival time is required.")
            .GreaterThan(x => x.DepartureTime).WithMessage("Arrival time must be after departure time.");

        RuleFor(x => x.BasePrice)
            .GreaterThan(0).WithMessage("Base price must be positive.");

        RuleFor(x => x.AircraftId)
            .NotEmpty().WithMessage("Aircraft is required.");

        RuleFor(x => x.AvailableSeats)
            .GreaterThan(0).WithMessage("Available seats must be positive.")
            .LessThanOrEqualTo(999).WithMessage("Available seats cannot exceed 999.");
    }
}