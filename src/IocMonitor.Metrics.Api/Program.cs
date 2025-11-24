using IocMonitor.Infrastructure.Data;
using IocMonitor.IoC;
using IocMonitor.IoC.Configuration;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterMetricsApiServices(builder.Configuration);

var app = builder.Build();

await InitialDbCreation.InitializeDatabasesAsync(app.Services);

if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

try
{
    app.MapControllers();
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("ReflectionTypeLoadException:");
    foreach (var loaderException in ex.LoaderExceptions)
    {
        Console.WriteLine($"  - {loaderException?.Message}");
    }
    throw;
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
