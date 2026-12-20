using FluentValidation;

namespace FlightReservation.Application.Flights.Commands.CancelFlight;

public class CancelFlightCommandValidator : AbstractValidator<CancelFlightCommand>
{
    public CancelFlightCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Flight ID is required.");
    }
}