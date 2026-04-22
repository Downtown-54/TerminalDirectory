using TerminalDirectory.Entities;
using TerminalDirectory.Models;

namespace TerminalDirectory.Tests.Models;

public class TerminalDtoMapperTests
{
    [Fact]
    public void ToEntity_MapsTerminalDtoToOfficeWithCoordinatesAndPhones()
    {
        var dto = new TerminalDto
        {
            Code = "MSK-001",
            CityCode = 77,
            Uuid = Guid.NewGuid().ToString(),
            Type = "pvz",
            CountryCode = "RU",
            Coordinates = new CoordinatesDto
            {
                Latitude = 55.7558,
                Longitude = 37.6173
            },
            AddressRegion = "Московская область",
            AddressCity = "Москва",
            AddressStreet = "Тверская",
            AddressHouseNumber = "1",
            AddressApartment = 10,
            WorkTime = "Пн-Вс: 09:00-21:00",
            Phones =
            [
                new PhoneDto { PhoneNumber = "+7(495)000-00-01", Additional = "доб. 101" },
                new PhoneDto { PhoneNumber = "   " },
                new PhoneDto { PhoneNumber = "+7(495)000-00-02" }
            ]
        };

        var office = TerminalDtoMapper.ToEntity(dto);

        Assert.Equal(dto.Code, office.Code);
        Assert.Equal(dto.CityCode, office.CityCode);
        Assert.Equal(dto.Uuid, office.Uuid);
        Assert.Equal(OfficeType.PVZ, office.Type);
        Assert.Equal("RU", office.CountryCode);
        Assert.Equal("Москва", office.AddressCity);
        Assert.Equal(55.7558, office.Coordinates.Latitude);
        Assert.Equal(37.6173, office.Coordinates.Longitude);
        Assert.Equal(2, office.Phones.Count);
        Assert.Contains(office.Phones, p => p.PhoneNumber == "+7(495)000-00-01" && p.Additional == "доб. 101");
        Assert.Contains(office.Phones, p => p.PhoneNumber == "+7(495)000-00-02");
    }

    [Fact]
    public void ToEntity_UsesNullTypeForUnknownOfficeType()
    {
        var dto = new TerminalDto
        {
            CityCode = 1,
            CountryCode = "RU",
            Type = "unsupported",
            WorkTime = "Круглосуточно"
        };

        var office = TerminalDtoMapper.ToEntity(dto);

        Assert.Null(office.Type);
        Assert.Equal(0, office.Coordinates.Latitude);
        Assert.Equal(0, office.Coordinates.Longitude);
    }
}
