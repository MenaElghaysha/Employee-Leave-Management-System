using EmployeeLeaveManagement.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    private const string RefreshCookie = "refresh_token";

    [HttpPost("login")]
    public async Task<AuthDto> Login(LoginDto dto, CancellationToken ct) =>
        Respond(await auth.LoginAsync(dto, ct));

    [HttpPost("refresh")]
    public async Task<AuthDto> Refresh(CancellationToken ct) =>
        Respond(await auth.RefreshAsync(Request.Cookies[RefreshCookie], ct));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await auth.LogoutAsync(Request.Cookies[RefreshCookie], ct);
        Response.Cookies.Delete(RefreshCookie, CookieOptions());
        return NoContent();
    }

    private AuthDto Respond(AuthResult result)
    {
        Response.Cookies.Append(RefreshCookie, result.RefreshToken, CookieOptions(result.RefreshTokenExpiresAt));
        return result.Response;
    }

    private CookieOptions CookieOptions(DateTime? expiresAt = null) => new()
    {
        HttpOnly = true,
        Secure = Request.IsHttps,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth",
        Expires = expiresAt
    };
}
