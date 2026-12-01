public interface IHealthCheckService
{
    Task<bool> CheckupAsync();
}