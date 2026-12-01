using Microsoft.Extensions.DependencyInjection;
using pdf_image_generator.application.services;

namespace pdf_image_generator.application.configuration;

public class ApplicationConfig
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IHealthCheckService, ConsoleHealthCheckService>();
    }
}