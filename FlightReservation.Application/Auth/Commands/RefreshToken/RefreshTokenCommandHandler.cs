using FlightReservation.Application.Auth.Commands.Register;
using FlightReservation.Application.Common;
using FlightReservation.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlightReservation.Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    IApplicationDbContext context,
    IJwtTokenService jwtTokenService) : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

        if (refreshToken is null || !refreshToken.IsActive())
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        // Revoke old token
        var newRefreshToken = jwtTokenService.GenerateRefreshToken();
        var newRefreshTokenEntity = FlightReservation.Domain.Entities.RefreshToken.Create(refreshToken.UserId, newRefreshToken, 7);

        context.RefreshTokens.Remove(refreshToken);
        context.RefreshTokens.Add(newRefreshTokenEntity);
        await context.SaveChangesAsync(cancellationToken);

        var accessToken = jwtTokenService.GenerateAccessToken(refreshToken.User);
        return new AuthResponse(accessToken, newRefreshToken, refreshToken.UserId);
    }
}