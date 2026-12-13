using System.Security.Claims;

namespace ServiceAdvice.Api.Services;

public sealed record CurrentUser(int Id, string Role, int? DealerId);

public static class UserContext
{
    public static CurrentUser Get(ClaimsPrincipal principal)
    {
        var idText = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = principal.FindFirstValue(ClaimTypes.Role);
        var dealerText = principal.FindFirstValue("dealerId");
        if (!int.TryParse(idText, out var id) || string.IsNullOrWhiteSpace(role))
            throw new ApiException(StatusCodes.Status401Unauthorized, "Ogiltig inloggning.");
        return new CurrentUser(id, role, int.TryParse(dealerText, out var dealerId) ? dealerId : null);
    }
}
