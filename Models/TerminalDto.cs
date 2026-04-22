using System.Text.Json.Serialization;
using TerminalDirectory.Entities;

namespace TerminalDirectory.Models;

public sealed class TerminalDto
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("cityCode")]
    public int CityCode { get; set; }

    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("countryCode")]
    public string CountryCode { get; set; } = default!;

    [JsonPropertyName("coordinates")]
    public CoordinatesDto? Coordinates { get; set; }

    [JsonPropertyName("addressRegion")]
    public string? AddressRegion { get; set; }

    [JsonPropertyName("addressCity")]
    public string? AddressCity { get; set; }

    [JsonPropertyName("addressStreet")]
    public string? AddressStreet { get; set; }

    [JsonPropertyName("addressHouseNumber")]
    public string? AddressHouseNumber { get; set; }

    [JsonPropertyName("addressApartment")]
    public int? AddressApartment { get; set; }

    [JsonPropertyName("workTime")]
    public string WorkTime { get; set; } = string.Empty;

    [JsonPropertyName("phones")]
    public List<PhoneDto>? Phones { get; set; }
}

public sealed class CoordinatesDto
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}

public sealed class PhoneDto
{
    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber { get; set; } = default!;

    [JsonPropertyName("additional")]
    public string? Additional { get; set; }
}

public static class TerminalDtoMapper
{
    public static Office ToEntity(TerminalDto dto)
    {
        OfficeType? officeType = dto.Type?.ToUpperInvariant() switch
        {
            "PVZ" => OfficeType.PVZ,
            "POSTAMAT" => OfficeType.POSTAMAT,
            "WAREHOUSE" => OfficeType.WAREHOUSE,
            _ => null
        };

        var office = new Office
        {
            Code = dto.Code,
            CityCode = dto.CityCode,
            Uuid = dto.Uuid,
            Type = officeType,
            CountryCode = dto.CountryCode ?? string.Empty,
            Coordinates = new Coordinates
            {
                Latitude = dto.Coordinates?.Latitude ?? 0,
                Longitude = dto.Coordinates?.Longitude ?? 0
            },
            AddressRegion = dto.AddressRegion,
            AddressCity = dto.AddressCity,
            AddressStreet = dto.AddressStreet,
            AddressHouseNumber = dto.AddressHouseNumber,
            AddressApartment = dto.AddressApartment,
            WorkTime = dto.WorkTime
        };

        if (dto.Phones is { Count: > 0 })
        {
            foreach (var phone in dto.Phones.Where(p => !string.IsNullOrWhiteSpace(p.PhoneNumber)))
            {
                office.Phones.Add(new Phone
                {
                    PhoneNumber = phone.PhoneNumber,
                    Additional = phone.Additional
                });
            }
        }

        return office;
    }
}
