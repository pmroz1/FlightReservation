using MediatR;

namespace FlightReservation.Application.Flights.Commands.CancelFlight;

public record CancelFlightCommand(Guid Id) : IRequest<bool>;