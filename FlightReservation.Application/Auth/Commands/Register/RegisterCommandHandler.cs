using FlightReservation.Application.Common;
using FlightReservation.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Auth.Commands.Register;

public class RegisterCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await context.Users
            .AnyAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (existingUser)
            throw new InvalidOperationException("Email already registered.");

        var user = FlightReservation.Domain.Entities.User.Create(
            request.Email,
            passwordHasher.Hash(request.Password),
            request.FirstName,
            request.LastName,
            UserRole.Passenger);

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return GenerateAuthResponse(user);
    }

    private AuthResponse GenerateAuthResponse(User user)
    {
        var accessToken = jwtTokenService.GenerateAccessToken(user);
        var refreshToken = jwtTokenService.GenerateRefreshToken();

        var refreshTokenEntity = FlightReservation.Domain.Entities.RefreshToken.Create(user.Id, refreshToken, 7);
        context.RefreshTokens.Add(refreshTokenEntity);

        return new AuthResponse(accessToken, refreshToken, user.Id);
    }
}