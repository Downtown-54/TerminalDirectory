using Microsoft.AspNetCore.Mvc;
using TerminalDirectory.Models;
using TerminalDirectory.Services;

namespace TerminalDirectory.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class OfficesController : ControllerBase
{
    private readonly IOfficeQueryService _queryService;
    private readonly ILogger<OfficesController> _logger;

    public OfficesController(
        IOfficeQueryService queryService,
        ILogger<OfficesController> logger)
    {
        _queryService = queryService;
        _logger = logger;
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<OfficeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<OfficeResponse>>> SearchOffices(
        [FromQuery] string city,
        [FromQuery] string? region,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest(new { message = "Параметр запроса 'city' обязателен." });
        }

        _logger.LogInformation("Поиск офисов по городу {City} и региону {Region}", city, region);

        var offices = await _queryService.SearchByCityAndRegionAsync(city, region, ct);
        var response = offices.Select(OfficeResponseMapper.ToResponse).ToList();

        _logger.LogInformation(
            "Возвращено {Count} офисов для города {City} и региона {Region}",
            response.Count,
            city,
            region);

        return Ok(response);
    }

    [HttpGet("city-code")]
    [ProducesResponseType(typeof(CityCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CityCodeResponse>> GetCityCode(
        [FromQuery] string city,
        [FromQuery] string? region,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest(new { message = "Параметр запроса 'city' обязателен." });
        }

        _logger.LogInformation("Поиск кода города по городу {City} и региону {Region}", city, region);

        var cityCode = await _queryService.GetCityCodeAsync(city, region, ct);

        if (cityCode is null)
        {
            _logger.LogWarning("Код города не найден для города {City} и региона {Region}", city, region);
            return NotFound(new { message = $"Офисы для города '{city}' не найдены." });
        }

        return Ok(new CityCodeResponse(cityCode.Value, city, region));
    }

    [HttpPost("import")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public IActionResult TriggerImport(
        [FromServices] ITerminalImportService importService,
        CancellationToken ct)
    {
        _ = Task.Run(() => importService.ImportAsync(ct), ct);
        return Accepted(new { message = "Импорт запущен в фоновом режиме." });
    }
}

public sealed record CityCodeResponse(int CityCode, string City, string? Region);
