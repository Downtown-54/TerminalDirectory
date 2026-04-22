using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TerminalDirectory.Services;

namespace TerminalDirectory.Tests.Services;

public class TerminalImportBackgroundServiceTests
{
    [Fact]
    public async Task StartAsync_TriggersImportImmediately()
    {
        var importTracker = new ImportTracker();
        var services = new ServiceCollection();
        services.AddScoped<ITerminalImportService>(_ => importTracker);

        await using var provider = services.BuildServiceProvider();

        var service = new TerminalImportBackgroundService(
            provider,
            NullLogger<TerminalImportBackgroundService>.Instance);

        await service.StartAsync(CancellationToken.None);

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await importTracker.WaitFirstCallAsync(timeout.Token);

        await service.StopAsync(CancellationToken.None);

        Assert.True(importTracker.CallCount >= 1);
    }

    private sealed class ImportTracker : ITerminalImportService
    {
        private readonly TaskCompletionSource _firstCall = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int CallCount { get; private set; }

        public Task ImportAsync(CancellationToken cancellationToken = default)
        {
            CallCount++;
            _firstCall.TrySetResult();
            return Task.CompletedTask;
        }

        public async Task WaitFirstCallAsync(CancellationToken cancellationToken)
        {
            using var registration = cancellationToken.Register(() => _firstCall.TrySetCanceled(cancellationToken));
            await _firstCall.Task;
        }
    }
}
