
using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Dashboard;
using EmployeeLeaveManagement.Application.Employees;
using EmployeeLeaveManagement.Application.Leave;
using EmployeeLeaveManagement.Application.Auth;
using EmployeeLeaveManagement.Application.Departments;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLeaveManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services
        .AddScoped<AuditService>()
        .AddScoped<AuthService>()
        .AddScoped<DashboardService>()
        .AddScoped<DepartmentService>()
        .AddScoped<EmployeeService>()
        .AddScoped<LeaveBalanceService>()
        .AddScoped<LeaveRequestService>()
        .AddScoped<LeaveTypeService>();
}
