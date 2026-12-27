using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Infrastructure.Persistence;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeManagement.Infrastructure.Persistence;

/// <summary>Creates demo data for development. Does nothing when the database already has employees.</summary>
public class DataSeeder(AppDbContext db, IPasswordService passwords, WorkCalendar calendar, TimeProvider clock)
{
    private const string Password = "Password123!";
    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    public async Task SeedAsync()
    {
        if (await db.Employees.AnyAsync()) return;

        var it = new Department { Name = "IT" };
        var hr = new Department { Name = "Human Resources" };
        var finance = new Department { Name = "Finance" };
        var sales = new Department { Name = "Sales" };

        var admin = NewEmployee("Layla Hassan", "admin", "HR Director", hr, Role.Administrator, null, 2016);
        var ahmed = NewEmployee("Ahmed Mostafa", "manager", "IT Manager", it, Role.Manager, admin, 2018);
        var nadia = NewEmployee("Nadia Farouk", "manager2", "Sales Manager", sales, Role.Manager, admin, 2019);
        var mohamed = NewEmployee("Mohamed Salah", "employee", "Software Developer", it, Role.Employee, ahmed, 2021);
        var sarah = NewEmployee("Sarah Ali", "sarah.ali", "QA Engineer", it, Role.Employee, ahmed, 2022);
        var omar = NewEmployee("Omar Khaled", "omar.khaled", "Sales Executive", sales, Role.Employee, nadia, 2020);
        var hana = NewEmployee("Hana Adel", "hana.adel", "UX Designer", it, Role.Employee, ahmed, 2023);
        db.Employees.AddRange(admin, ahmed, nadia, mohamed, sarah, omar, hana);

        string[] firstNames = ["Youssef", "Mona", "Karim", "Heba", "Tarek", "Salma", "Hany", "Dina"];
        string[] lastNames = ["Ibrahim", "Fathy", "Nabil"];
        for (var i = 0; i < 24; i++)
        {
            var first = firstNames[i % firstNames.Length];
            var last = lastNames[i / firstNames.Length];
            var (department, title, manager) = (i % 3) switch
            {
                0 => (it, "Support Engineer", ahmed),
                1 => (sales, "Sales Executive", nadia),
                _ => (finance, "Accountant", admin)
            };
            var employee = NewEmployee($"{first} {last}", $"{first}.{last}", title, department, Role.Employee, manager, 2017 + i % 8);
            employee.IsActive = i % 12 != 11;
            db.Employees.Add(employee);
        }

        var annual = new LeaveType { Name = "Annual Leave", DaysPerYear = 21 };
        var sick = new LeaveType { Name = "Sick Leave", DaysPerYear = 10 };
        db.LeaveTypes.AddRange(annual, sick);
        await db.SaveChangesAsync();

        // Requests go through the same domain rules as real ones, so the balances always add up.
        var year = Now.Year;
        var mohamedAnnual = NewBalance(mohamed, annual);
        Request(mohamedAnnual, new(year, 3, 1), new(year, 3, 7), "Family vacation").Approve(mohamedAnnual, ahmed.Id, Now);
        Request(mohamedAnnual, new(year, 6, 14), new(year, 6, 18), "Trip abroad")
            .Reject(mohamedAnnual, ahmed.Id, "Insufficient team coverage during this period.", Now);
        Request(mohamedAnnual, new(year, 12, 27), new(year, 12, 29), "Personal matters");

        // Hana is away right now. The dates stay inside the current year.
        var today = DateOnly.FromDateTime(Now);
        var from = today.AddDays(-2).Year == year ? today.AddDays(-2) : today;
        var to = today.AddDays(3).Year == year ? today.AddDays(3) : today;
        if (calendar.CountWorkingDays(from, to) > 0)
        {
            var hanaSick = NewBalance(hana, sick);
            Request(hanaSick, from, to, "Flu").Approve(hanaSick, ahmed.Id, Now);
        }

        var sarahAnnual = NewBalance(sarah, annual);
        Request(sarahAnnual, new(year, 12, 27), new(year, 12, 31), "Year-end holiday");

        var omarAnnual = NewBalance(omar, annual);
        Request(omarAnnual, new(year, 12, 20), new(year, 12, 24), "Wedding");

        await db.SaveChangesAsync();
    }

    private Employee NewEmployee(
        string name, string login, string title, Department department, Role role, Employee? manager, int hireYear) => new()
        {
            FullName = name,
            Email = $"{login}@company.com".ToLowerInvariant(),
            JobTitle = title,
            HireDate = new DateOnly(hireYear, 1 + name.Length % 12, 1 + login.Length),
            Department = department,
            Manager = manager,
            User = new User { Role = role, PasswordHash = passwords.Hash(Password) }
        };

    private LeaveBalance NewBalance(Employee employee, LeaveType type)
    {
        var balance = new LeaveBalance(employee.Id, type.Id, Now.Year, type.DaysPerYear);
        db.LeaveBalances.Add(balance);
        return balance;
    }

    private LeaveRequest Request(LeaveBalance balance, DateOnly start, DateOnly end, string reason)
    {
        var request = LeaveRequest.Submit(balance, start, end, reason, calendar, [], Now);
        db.LeaveRequests.Add(request);
        return request;
    }
}
