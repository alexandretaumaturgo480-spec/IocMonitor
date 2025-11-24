using IocMonitor.Infrastructure.Data;
using IocMonitor.IoC;
using IocMonitor.IoC.Configuration;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
 
builder.Services.RegisterIngestionApiServices(builder.Configuration);

var app = builder.Build();

await InitialDbCreation.InitializeDatabasesAsync(app.Services);
 
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();
  
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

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

app.MapHealthChecks("/health");

app.Run();
