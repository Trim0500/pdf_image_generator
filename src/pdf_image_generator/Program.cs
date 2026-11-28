using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Trace);
});
builder.Services.AddTransient<IHealthCheckService, ConsoleHealthCheckService>();
using IHost host = builder.Build();
using IServiceScope serviceScope = host.Services.CreateScope();
IServiceProvider provider = serviceScope.ServiceProvider;
var healthCheckService = provider.GetRequiredService<IHealthCheckService>();
await healthCheckService.CheckupAsync();

await host.RunAsync();
