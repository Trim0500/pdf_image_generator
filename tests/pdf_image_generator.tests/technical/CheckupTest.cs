using Moq;
using pdf_image_generator.application.services;
using pdf_image_generator.contracts.dtos;
using pdf_image_generator.contracts.interfaces.telemetry;

namespace pdf_image_generator.application.tests;

public class CheckupTest : IAsyncLifetime
{
    private Mock<ILoggerService>? _mockLoggerService;

    public async Task InitializeAsync()
    {
        _mockLoggerService = new Mock<ILoggerService>();
    }

    [Fact]
    public async Task TestCheckupAsync_MainExecutionPath_ShouldCompleteAndLog()
    {
        // Arrange/Given
        _mockLoggerService?.Setup(logger => logger.LogInfo(CreateLoggerDTOMatchDelegate()));
        
        // Act/When
        var sut = CreateSUT();
        var result = await sut.CheckupAsync();

        // Assert/Then
        Assert.True(result);

        _mockLoggerService?.Verify(logger => logger.LogInfo(CreateLoggerDTOMatchDelegate()), Times.AtLeastOnce);
    }

    public async Task DisposeAsync() { }

    private LoggerDTO CreateLoggerDTOMatchDelegate()
    {
        return It.Is<LoggerDTO>(dto => "HealthCheck" == dto.RootCaller
                                        && nameof(ConsoleHealthCheckService) == dto.ClassName
                                        && nameof(ConsoleHealthCheckService.CheckupAsync) == dto.MethodName);
    }

    private ConsoleHealthCheckService CreateSUT()
    {
        return new ConsoleHealthCheckService(_mockLoggerService?.Object ?? throw new InvalidOperationException("Mock logger is not initialized."));
    }
}
