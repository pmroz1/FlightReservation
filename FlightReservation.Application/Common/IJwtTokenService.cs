using FlightReservation.Domain.Entities;

namespace FlightReservation.Application.Common;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}