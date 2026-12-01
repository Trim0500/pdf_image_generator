using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using pdf_image_generator.infrastructure.telemetry;

public class InfrastructureConfig
{
    public static void ConfigureTelemetry(IServiceCollection services)
    {
        services.AddLogging(config =>
        {
            config.AddConsole();
            config.SetMinimumLevel(LogLevel.Information);
        });

        services.AddScoped<ILoggerService, ConsoleLogger>();
    }
}