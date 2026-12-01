using Microsoft.Extensions.Logging;
using pdf_image_generator.contracts.dtos;
using pdf_image_generator.contracts.interfaces.telemetry;

namespace pdf_image_generator.infrastructure.telemetry;

public class ConsoleLogger : ILoggerService
{
    private readonly ILogger<ConsoleLogger> _logger;

    public ConsoleLogger(ILogger<ConsoleLogger> logger)
    {
        _logger = logger;
    }
    
    public void LogError(LoggerDTO loggerDTO, Exception ex)
    {
        _logger.LogError(ex, ex.Message, loggerDTO.Args);
    }

    public void LogInfo(LoggerDTO loggerDTO)
    {
        _logger.LogInformation(loggerDTO.ToString(), loggerDTO.Args);
    }

    public void LogWarning(LoggerDTO loggerDTO)
    {
        _logger.LogWarning(loggerDTO.ToString(), loggerDTO.Args);
    }
}
