using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeLeaveManagement.Infrastructure.Security;

public class JwtOptions
{
    public string Key { get; init; } = "";
    public string Issuer { get; init; } = "EmployeeManagement";
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Key));
}

public static class AppClaims
{
    public const string UserId = "sub";
    public const string EmployeeId = "employee_id";
    public const string Name = "name";
    public const string Role = "role";
}
