
using Microsoft.AspNetCore.Identity;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain.Entities;

namespace EmployeeLeaveManagement.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}
