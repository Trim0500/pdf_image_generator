internal interface IHealthCheck
{
    Task<bool> CheckupAsync();
}