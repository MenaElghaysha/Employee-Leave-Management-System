using System.Security.Claims;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain;
using Microsoft.AspNetCore.Http;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeLeaveManagement.Infrastructure.Security;

/// <summary>Reads the signed-in user from the access token.</summary>
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int UserId => int.Parse(Claim(AppClaims.UserId));
    public int EmployeeId => int.Parse(Claim(AppClaims.EmployeeId));
    public string Name => Claim(AppClaims.Name);
    public Role Role => Enum.Parse<Role>(Claim(AppClaims.Role));

    private string Claim(string type) =>
        accessor.HttpContext?.User.FindFirstValue(type)
        ?? throw new UnauthorizedException("You need to sign in.");
}
