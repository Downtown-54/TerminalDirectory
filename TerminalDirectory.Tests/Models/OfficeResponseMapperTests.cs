using TerminalDirectory.Entities;
using TerminalDirectory.Models;

namespace TerminalDirectory.Tests.Models;

public class OfficeResponseMapperTests
{
    [Fact]
    public void ToResponse_MapsOfficeToApiModel()
    {
        var office = new Office
        {
            Id = 42,
            Code = "MSK-042",
            CityCode = 77,
            Uuid = Guid.NewGuid().ToString(),
            Type = OfficeType.WAREHOUSE,
            CountryCode = "RU",
            Coordinates = new Coordinates
            {
                Latitude = 55.7,
                Longitude = 37.6
            },
            AddressRegion = "Московская область",
            AddressCity = "Москва",
            AddressStreet = "Ленина",
            AddressHouseNumber = "12",
            AddressApartment = 3,
            WorkTime = "Пн-Пт: 09:00-18:00",
            Phones =
            [
                new Phone { PhoneNumber = "+7(495)111-11-11", Additional = "доб. 1" }
            ]
        };

        var response = OfficeResponseMapper.ToResponse(office);

        Assert.Equal(42, response.Id);
        Assert.Equal("WAREHOUSE", response.Type);
        Assert.Equal("RU", response.CountryCode);
        Assert.Equal(55.7, response.Coordinates.Latitude);
        Assert.Equal(37.6, response.Coordinates.Longitude);
        Assert.Single(response.Phones);
        Assert.Equal("+7(495)111-11-11", response.Phones[0].PhoneNumber);
    }
}
