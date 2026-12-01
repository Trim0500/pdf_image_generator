namespace pdf_image_generator.contracts.interfaces.services;

public interface IHealthCheckService
{
    Task<bool> CheckupAsync();
}