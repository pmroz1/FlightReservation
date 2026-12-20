using FlightReservation.Application.Auth.Commands.Register;
using MediatR;

namespace FlightReservation.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;