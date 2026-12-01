using pdf_image_generator.contracts.dtos;

namespace pdf_image_generator.contracts.interfaces.telemetry;

public interface ILoggerService
{
    void LogError(LoggerDTO loggerDTO, Exception ex);

    void LogInfo(LoggerDTO loggerDTO);

    void LogWarning(LoggerDTO loggerDTO);
}