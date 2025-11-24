using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IocMonitor.IoC.Configuration;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddIngestionApiOpenApi(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    public static IServiceCollection AddMetricsApiOpenApi(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app, string apiTitle = "API Documentation")
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", $"{apiTitle} v1");
                c.RoutePrefix = "swagger";
                c.DocumentTitle = apiTitle;
                c.DefaultModelsExpandDepth(-1);
                c.DisplayRequestDuration();
                c.EnableDeepLinking();
                c.EnableFilter();
                c.ShowExtensions();
            });
        }
        
        return app;
    }
}