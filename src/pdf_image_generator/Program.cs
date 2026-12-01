using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using pdf_image_generator.application.configuration;
using pdf_image_generator.contracts.interfaces.services;
using pdf_image_generator.infrastructure.configuration;

var builder = Host.CreateApplicationBuilder(args);
InfrastructureConfig.ConfigureTelemetry(builder.Services);
ApplicationConfig.ConfigureServices(builder.Services);

using IHost host = builder.Build();
using IServiceScope serviceScope = host.Services.CreateScope();
IServiceProvider provider = serviceScope.ServiceProvider;
var healthCheckService = provider.GetRequiredService<IHealthCheckService>();
await healthCheckService.CheckupAsync();

await host.RunAsync();
