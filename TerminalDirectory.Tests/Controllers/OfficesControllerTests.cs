using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using TerminalDirectory.Controllers;
using TerminalDirectory.Entities;
using TerminalDirectory.Models;
using TerminalDirectory.Services;

namespace TerminalDirectory.Tests.Controllers;

public class OfficesControllerTests
{
    [Fact]
    public async Task SearchOffices_ReturnsBadRequest_WhenCityIsEmpty()
    {
        var controller = CreateController(new FakeOfficeQueryService());

        var result = await controller.SearchOffices(" ", null, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task SearchOffices_ReturnsMappedOffices_WhenServiceFindsMatches()
    {
        var service = new FakeOfficeQueryService
        {
            Offices =
            [
                new Office
                {
                    Id = 1,
                    Code = "MSK-001",
                    CityCode = 77,
                    Type = OfficeType.PVZ,
                    CountryCode = "RU",
                    Coordinates = new Coordinates { Latitude = 55.75, Longitude = 37.61 },
                    AddressCity = "Москва",
                    AddressRegion = "Московская область",
                    WorkTime = "Пн-Вс: 09:00-21:00",
                    Phones = [new Phone { PhoneNumber = "+7(495)123-45-67" }]
                }
            ]
        };

        var controller = CreateController(service);

        var result = await controller.SearchOffices("Москва", "Московская область", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsAssignableFrom<IReadOnlyList<OfficeResponse>>(ok.Value);
        Assert.Single(payload);
        Assert.Equal("MSK-001", payload[0].Code);
        Assert.Equal("Москва", payload[0].AddressCity);
    }

    [Fact]
    public async Task GetCityCode_ReturnsNotFound_WhenServiceReturnsNull()
    {
        var controller = CreateController(new FakeOfficeQueryService());

        var result = await controller.GetCityCode("Тула", "Тульская область", CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetCityCode_ReturnsResponse_WhenServiceReturnsValue()
    {
        var controller = CreateController(new FakeOfficeQueryService { CityCode = 77 });

        var result = await controller.GetCityCode("Москва", "Московская область", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<CityCodeResponse>(ok.Value);
        Assert.Equal(77, payload.CityCode);
        Assert.Equal("Москва", payload.City);
    }

    private static OfficesController CreateController(IOfficeQueryService service) =>
        new(service, NullLogger<OfficesController>.Instance);

    private sealed class FakeOfficeQueryService : IOfficeQueryService
    {
        public IReadOnlyList<Office> Offices { get; init; } = [];

        public int? CityCode { get; init; }

        public Task<int?> GetCityCodeAsync(string city, string? region, CancellationToken ct = default) =>
            Task.FromResult(CityCode);

        public Task<IReadOnlyList<Office>> SearchByCityAndRegionAsync(string city, string? region, CancellationToken ct = default) =>
            Task.FromResult(Offices);
    }
}
