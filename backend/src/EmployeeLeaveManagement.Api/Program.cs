using System.Text.Json.Serialization;
using EmployeeLeaveManagement.Api.Errors;
using EmployeeLeaveManagement.Application;
using EmployeeLeaveManagement.Infrastructure.Persistence;
using EmployeeLeaveManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.JsonSerializerOptions.RespectRequiredConstructorParameters = true;
    })
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = ErrorResponse.FromModelState);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
    if (app.Configuration.GetValue<bool>("SeedDemoData"))
        await scope.ServiceProvider.GetRequiredService<DataSeeder>().SeedAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages(ErrorResponse.WriteForStatusCodeAsync);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
