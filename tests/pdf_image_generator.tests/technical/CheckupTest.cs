using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Moq;

namespace pdf_image_generator.tests;

public class CheckupTest : IAsyncLifetime
{
    private FakeLogger<ConsoleHealthCheckService>? _fakeLogger;

    public async Task InitializeAsync()
    {
        _fakeLogger = new FakeLogger<ConsoleHealthCheckService>();
    }

    [Fact]
    public async Task TestCheckupAsync_MainExecutionPath_ShouldCompleteAndLog()
    {
        // Arrange/Given
        
        // Act/When
        var sut = CreateSUT();
        var result = await sut.CheckupAsync();

        // Assert/Then
        Assert.True(result);

        var logEntries = _fakeLogger?.Collector.GetSnapshot();
        Assert.NotNull(logEntries);
        Assert.True(1 <= logEntries.Count);
        Assert.True(logEntries.All(entry => entry.Level == LogLevel.Trace));
    }

    public async Task DisposeAsync() { }

    private ConsoleHealthCheckService CreateSUT()
    {
        return new ConsoleHealthCheckService(_fakeLogger ?? throw new InvalidOperationException("Mock logger is not initialized."));
    }
}
