using FluentValidation;

namespace FlightReservation.Application.Reservations.Commands.CreateReservation;

public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FlightId)
            .NotEmpty().WithMessage("Flight ID is required.");

        RuleFor(x => x.SeatCount)
            .GreaterThan(0).WithMessage("Seat count must be positive.")
            .LessThanOrEqualTo(9).WithMessage("Maximum 9 seats per reservation.");
    }
}