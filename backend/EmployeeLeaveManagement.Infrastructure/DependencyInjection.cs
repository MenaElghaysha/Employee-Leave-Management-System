using System.Security.Claims;

using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using EmployeeLeaveManagement.Infrastructure.Persistence;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain;
using EmployeeLeaveManagement.Infrastructure.Security;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(configuration.GetConnectionString("Default")));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<DataSeeder>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(new WorkCalendar(
            configuration.GetSection("WeekendDays").Get<DayOfWeek[]>() ?? [DayOfWeek.Friday, DayOfWeek.Saturday]));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSingleton<IPasswordService, PasswordService>();

        return services.AddJwtAuthentication(configuration);
    }

    private static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        if (jwt.Key.Length < 32)
            throw new InvalidOperationException("Set 'Jwt:Key' (environment variable Jwt__Key) to a secret of at least 32 characters.");

        services.AddSingleton(jwt);
        services.AddSingleton<ITokenService, TokenService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Issuer,
                IssuerSigningKey = jwt.SigningKey,
                NameClaimType = AppClaims.Name,
                RoleClaimType = AppClaims.Role,
                ClockSkew = TimeSpan.Zero
            };
            o.Events = new JwtBearerEvents { OnTokenValidated = EnsureUserIsCurrentAsync };
        });

        // Every endpoint requires a signed-in user unless it is marked [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    /// <summary>Deactivation and role changes take effect immediately, not when the token expires.</summary>
    private static async Task EnsureUserIsCurrentAsync(TokenValidatedContext context)
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var userId = int.Parse(context.Principal!.FindFirstValue(AppClaims.UserId)!);
        var role = Enum.Parse<Role>(context.Principal!.FindFirstValue(AppClaims.Role)!);

        if (!await db.Users.AnyAsync(u => u.Id == userId && u.Role == role && u.Employee.IsActive))
            context.Fail("The user was deactivated or has a new role.");
    }
}
