using System.Security.Claims;
using FlightReservation.Application.Common;

namespace FlightReservation.API.Auth;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid UserId =>
        User?.FindFirst(ClaimTypes.NameIdentifier)?.Value is string id && Guid.TryParse(id, out var parsed)
            ? parsed
            : Guid.Empty;

    public string? Email => User?.FindFirst(ClaimTypes.Email)?.Value;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
}