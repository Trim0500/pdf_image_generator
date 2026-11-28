using Microsoft.Extensions.Logging;
using pdf_image_generator.contracts.dtos;

public class ConsoleHealthCheckService : IHealthCheckService
{
    private readonly ILogger<ConsoleHealthCheckService> _logger;

    public ConsoleHealthCheckService(ILogger<ConsoleHealthCheckService> logger)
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
        _logger.LogTrace(loggerDTO.ToString(), loggerDTO.Args);

        await Task.Delay(100);

        Console.WriteLine("Health check completed successfully!");

        loggerDTO.Message = "Health check completed successfully!";
        _logger.LogTrace(loggerDTO.ToString(), loggerDTO.Args);
        
        return true;
    }
}