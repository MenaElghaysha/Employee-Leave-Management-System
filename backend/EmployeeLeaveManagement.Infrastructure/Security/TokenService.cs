using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Infrastructure.Security;
using EmployeeLeaveManagement.Domain.Entities;

namespace EmployeeManagement.Infrastructure.Security;

public class TokenService(JwtOptions options, TimeProvider clock) : ITokenService
{
    public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(options.RefreshTokenDays);

    public string CreateAccessToken(User user) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = options.Issuer,
        Audience = options.Issuer,
        Expires = clock.GetUtcNow().UtcDateTime.AddMinutes(options.AccessTokenMinutes),
        SigningCredentials = new SigningCredentials(options.SigningKey, SecurityAlgorithms.HmacSha256),
        Subject = new ClaimsIdentity(
        [
            new Claim(AppClaims.UserId, user.Id.ToString()),
            new Claim(AppClaims.EmployeeId, user.EmployeeId.ToString()),
            new Claim(AppClaims.Name, user.Employee.FullName),
            new Claim(AppClaims.Role, user.Role.ToString())
        ])
    });

    public string CreateRefreshToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    /// <summary>Only the hash is stored, so a leaked database does not expose usable tokens.</summary>
    public string HashRefreshToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
