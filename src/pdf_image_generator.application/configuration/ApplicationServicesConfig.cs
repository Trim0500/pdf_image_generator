using Microsoft.Extensions.DependencyInjection;

public class ApplicationServicesConfig
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IHealthCheckService, ConsoleHealthCheckService>();
    }
}