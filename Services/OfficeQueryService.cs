using Microsoft.EntityFrameworkCore;
using TerminalDirectory.Data;
using TerminalDirectory.Entities;

namespace TerminalDirectory.Services;

public interface IOfficeQueryService
{
    Task<IReadOnlyList<Office>> SearchByCityAndRegionAsync(
        string city,
        string? region,
        CancellationToken ct = default);

    Task<int?> GetCityCodeAsync(
        string city,
        string? region,
        CancellationToken ct = default);
}

public sealed class OfficeQueryService : IOfficeQueryService
{
    private readonly DellinDictionaryDbContext _db;
    private readonly ILogger<OfficeQueryService> _logger;

    public OfficeQueryService(
        DellinDictionaryDbContext db,
        ILogger<OfficeQueryService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Office>> SearchByCityAndRegionAsync(
        string city,
        string? region,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(city);

        city = city.Trim();
        region = string.IsNullOrWhiteSpace(region) ? null : region.Trim();

        var query = _db.Offices
            .Include(o => o.Phones)
            .AsNoTracking()
            .Where(o => o.AddressCity != null && EF.Functions.ILike(o.AddressCity, $"%{city}%"));

        if (region is not null)
        {
            query = query.Where(o => o.AddressRegion != null && EF.Functions.ILike(o.AddressRegion, $"%{region}%"));
        }

        var offices = await query
            .OrderBy(o => o.AddressCity)
            .ThenBy(o => o.AddressStreet)
            .ThenBy(o => o.AddressHouseNumber)
            .ToListAsync(ct);

        _logger.LogInformation(
            "Найдено {Count} офисов для города {City} и региона {Region}",
            offices.Count,
            city,
            region);

        return offices;
    }

    public async Task<int?> GetCityCodeAsync(
        string city,
        string? region,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(city);

        city = city.Trim();
        region = string.IsNullOrWhiteSpace(region) ? null : region.Trim();

        var query = _db.Offices
            .AsNoTracking()
            .Where(o => o.AddressCity != null && EF.Functions.ILike(o.AddressCity, $"%{city}%"));

        if (region is not null)
        {
            query = query.Where(o => o.AddressRegion != null && EF.Functions.ILike(o.AddressRegion, $"%{region}%"));
        }

        var cityCode = await query
            .Select(o => o.CityCode)
            .Distinct()
            .OrderBy(code => code)
            .Select(code => (int?)code)
            .FirstOrDefaultAsync(ct);

        _logger.LogInformation(
            "Найден код города {CityCode} для города {City} и региона {Region}",
            cityCode,
            city,
            region);

        return cityCode;
    }
}
