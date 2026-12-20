using MediatR;

namespace FlightReservation.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : IRequest<AuthResponse>;

public record AuthResponse(string AccessToken, string RefreshToken, Guid UserId);