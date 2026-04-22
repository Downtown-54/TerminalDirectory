namespace TerminalDirectory.Services;

public sealed class TerminalImportBackgroundService : BackgroundService
{
    private static readonly TimeZoneInfo MoscowTimeZone = ResolveMoscowTimeZone();

    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TerminalImportBackgroundService> _logger;

    public TerminalImportBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<TerminalImportBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Фоновая служба импорта терминалов запущена");

        await RunImportAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = GetDelayUntilNextRun();

            _logger.LogInformation(
                "Следующий импорт терминалов запланирован через {Delay}, запуск в 02:00 MSK",
                delay);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            await RunImportAsync(stoppingToken);
        }

        _logger.LogInformation("Фоновая служба импорта терминалов остановлена");
    }

    private async Task RunImportAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = _serviceProvider.CreateAsyncScope();
            var importService = scope.ServiceProvider.GetRequiredService<ITerminalImportService>();
            await importService.ImportAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Импорт терминалов отменен из-за остановки службы");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка импорта терминалов: {Exception}", ex.Message);
        }
    }

    private static TimeSpan GetDelayUntilNextRun()
    {
        var nowMsk = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MoscowTimeZone);
        var nextRunMsk = nowMsk.Date.AddHours(2);

        if (nowMsk >= nextRunMsk)
        {
            nextRunMsk = nextRunMsk.AddDays(1);
        }

        var nextRunUtc = TimeZoneInfo.ConvertTimeToUtc(nextRunMsk, MoscowTimeZone);
        return nextRunUtc - DateTime.UtcNow;
    }

    private static TimeZoneInfo ResolveMoscowTimeZone()
    {
        foreach (var timeZoneId in new[] { "Russian Standard Time", "Europe/Moscow" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            }
            catch (TimeZoneNotFoundException)
            {
            }
        }

        throw new InvalidOperationException("Часовой пояс Москвы недоступен на этом хосте.");
    }
}
