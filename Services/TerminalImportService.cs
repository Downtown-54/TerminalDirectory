using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TerminalDirectory.Data;
using TerminalDirectory.Entities;
using TerminalDirectory.Models;

namespace TerminalDirectory.Services;

public interface ITerminalImportService
{
    Task ImportAsync(CancellationToken cancellationToken = default);
}

public sealed class TerminalImportService : ITerminalImportService
{
    private const string JsonFilePath = "files/terminals.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IDbContextFactory<DellinDictionaryDbContext> _dbFactory;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<TerminalImportService> _logger;

    public TerminalImportService(
        IDbContextFactory<DellinDictionaryDbContext> dbFactory,
        IWebHostEnvironment environment,
        ILogger<TerminalImportService> logger)
    {
        _dbFactory = dbFactory;
        _environment = environment;
        _logger = logger;
    }

    public async Task ImportAsync(CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_environment.ContentRootPath, JsonFilePath);
        _logger.LogInformation("Начат импорт терминалов из файла {FilePath}", filePath);

        try
        {
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Файл терминалов {FilePath} не найден", filePath);
                return;
            }

            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 65_536,
                useAsync: true);

            List<TerminalDto>? terminals;

            try
            {
                terminals = await JsonSerializer.DeserializeAsync<List<TerminalDto>>(
                    stream,
                    JsonOptions,
                    cancellationToken);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Ошибка десериализации JSON при импорте: {Exception}", ex.Message);
                return;
            }

            if (terminals is null || terminals.Count == 0)
            {
                _logger.LogWarning("JSON-файл терминалов не содержит данных");
                return;
            }

            _logger.LogInformation("Загружено {Count} терминалов из JSON", terminals.Count);

            var offices = terminals.Select(TerminalDtoMapper.ToEntity).ToList();

            await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
            var strategy = db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    var oldOfficeCount = await db.Offices.CountAsync(cancellationToken);

                    await db.Phones.ExecuteDeleteAsync(cancellationToken);
                    await db.Offices.ExecuteDeleteAsync(cancellationToken);

                    _logger.LogInformation("Удалено {OldCount} старых записей офисов", oldOfficeCount);

                    var phoneCount = offices.Sum(office => office.Phones.Count);

                    await db.Offices.AddRangeAsync(offices, cancellationToken);
                    await db.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("Сохранено {NewCount} новых терминалов", offices.Count);
                    _logger.LogInformation("Сохранено {PhoneCount} телефонов", phoneCount);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "Ошибка транзакции импорта: {Exception}", ex.Message);
                    throw;
                }
            });
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Импорт отменен");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка импорта: {Exception}", ex.Message);
        }
    }
}