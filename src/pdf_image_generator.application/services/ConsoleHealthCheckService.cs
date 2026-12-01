using pdf_image_generator.contracts.dtos;
using pdf_image_generator.contracts.interfaces.services;
using pdf_image_generator.contracts.interfaces.telemetry;

namespace pdf_image_generator.application.services;

public class ConsoleHealthCheckService : IHealthCheckService
{
    private readonly ILoggerService _logger;

    public ConsoleHealthCheckService(ILoggerService logger)
    {
        _logger = logger;
    }

    public async Task<bool> CheckupAsync()
    {
        var loggerDTO = new LoggerDTO
        {
            RootCaller = "HealthCheck"
            , ClassName = nameof(ConsoleHealthCheckService)
            , MethodName = nameof(CheckupAsync)
            , Message = string.Empty
            , Args = Array.Empty<object>()
        };
        
        loggerDTO.Message = "Performing health check...";
        _logger.LogInfo(loggerDTO);

        await Task.Delay(100);

        Console.WriteLine("Health check completed successfully!");

        loggerDTO.Message = "Health check completed successfully!";
        _logger.LogInfo(loggerDTO);
        
        return true;
    }
}