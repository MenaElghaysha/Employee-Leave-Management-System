using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Domain.Enums;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Application.Common;
// using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Application.Auth;

public record LoginDto([Required] string Email, [Required] string Password);

public record CurrentUserDto(int EmployeeId, string FullName, string Email, Role Role);

public record AuthDto(string AccessToken, CurrentUserDto User);

/// <summary>The refresh token is kept out of <see cref="AuthDto"/> because it travels in an HttpOnly cookie.</summary>
public record AuthResult(AuthDto Response, string RefreshToken, DateTime RefreshTokenExpiresAt);

public class AuthService(
    IAppDbContext db, ITokenService tokens, IPasswordService passwords, TimeProvider clock)
{
    public async Task<AuthResult> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await db.Users.Include(u => u.Employee)
            .SingleOrDefaultAsync(u => u.Employee.Email == email && u.Employee.IsActive, ct);

        if (user is null || !passwords.Verify(user.PasswordHash, dto.Password))
            throw new UnauthorizedException("Incorrect email or password.");

        var now = clock.GetUtcNow().UtcDateTime;
        db.RefreshTokens.RemoveRange(db.RefreshTokens.Where(t => t.UserId == user.Id && t.ExpiresAt <= now));

        return await IssueTokensAsync(user, ct);
    }

    /// <summary>Exchanges a refresh token for new tokens. Each refresh token works only once.</summary>
    public async Task<AuthResult> RefreshAsync(string? refreshToken, CancellationToken ct)
    {
        var token = await FindTokenAsync(refreshToken, ct);

        if (token is null || token.ExpiresAt <= clock.GetUtcNow().UtcDateTime || !token.User.Employee.IsActive)
            throw new UnauthorizedException("Your session has expired. Please sign in again.");

        db.RefreshTokens.Remove(token);
        return await IssueTokensAsync(token.User, ct);
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct)
    {
        if (await FindTokenAsync(refreshToken, ct) is not { } token) return;

        db.RefreshTokens.Remove(token);
        await db.SaveChangesAsync(ct);
    }

    private async Task<RefreshToken?> FindTokenAsync(string? refreshToken, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(refreshToken)) return null;

        var hash = tokens.HashRefreshToken(refreshToken);
        return await db.RefreshTokens.Include(t => t.User.Employee).SingleOrDefaultAsync(t => t.TokenHash == hash, ct);
    }

    private async Task<AuthResult> IssueTokensAsync(User user, CancellationToken ct)
    {
        var refreshToken = tokens.CreateRefreshToken();
        var expiresAt = clock.GetUtcNow().UtcDateTime + tokens.RefreshTokenLifetime;

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokens.HashRefreshToken(refreshToken),
            ExpiresAt = expiresAt
        });
        await db.SaveChangesAsync(ct);

        var employee = user.Employee;
        var currentUser = new CurrentUserDto(employee.Id, employee.FullName, employee.Email, user.Role);
        return new AuthResult(new AuthDto(tokens.CreateAccessToken(user), currentUser), refreshToken, expiresAt);
    }
}
