using FlightReservation.Application.Auth.Commands.Register;
using MediatR;

namespace FlightReservation.Application.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;