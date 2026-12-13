using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Data;

namespace ServiceAdvice.Api.Services;

public sealed class AuthService(AppDbContext db, PasswordService passwords, TokenService tokens)
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.Include(x => x.Dealer).SingleOrDefaultAsync(x => x.Email == email);
        if (user is null || !passwords.Verify(request.Password, user.PasswordHash))
            throw new ApiException(StatusCodes.Status401Unauthorized, "Fel e-post eller lösenord.");
        return new LoginResponse(tokens.Create(user), ToResponse(user));
    }

    public async Task<UserResponse> GetUserAsync(int userId)
    {
        var user = await db.Users.Include(x => x.Dealer).SingleOrDefaultAsync(x => x.Id == userId)
            ?? throw new ApiException(StatusCodes.Status401Unauthorized, "Användaren finns inte.");
        return ToResponse(user);
    }

    private static UserResponse ToResponse(Domain.AppUser user) =>
        new(user.Id, user.Name, user.Email, user.Role, user.DealerId, user.Dealer?.Name);
}
