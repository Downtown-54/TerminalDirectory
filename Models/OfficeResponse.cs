using TerminalDirectory.Entities;

namespace TerminalDirectory.Models;

public sealed record OfficeResponse(
    int Id,
    string? Code,
    int CityCode,
    string? Uuid,
    string? Type,
    string CountryCode,
    CoordinatesResponse Coordinates,
    string? AddressRegion,
    string? AddressCity,
    string? AddressStreet,
    string? AddressHouseNumber,
    int? AddressApartment,
    string WorkTime,
    IReadOnlyList<PhoneResponse> Phones
);

public sealed record CoordinatesResponse(
    double Latitude,
    double Longitude
);

public sealed record PhoneResponse(
    string PhoneNumber,
    string? Additional
);

public static class OfficeResponseMapper
{
    public static OfficeResponse ToResponse(Office office) => new(
        Id: office.Id,
        Code: office.Code,
        CityCode: office.CityCode,
        Uuid: office.Uuid,
        Type: office.Type?.ToString(),
        CountryCode: office.CountryCode,
        Coordinates: new CoordinatesResponse(
            office.Coordinates.Latitude,
            office.Coordinates.Longitude),
        AddressRegion: office.AddressRegion,
        AddressCity: office.AddressCity,
        AddressStreet: office.AddressStreet,
        AddressHouseNumber: office.AddressHouseNumber,
        AddressApartment: office.AddressApartment,
        WorkTime: office.WorkTime,
        Phones: office.Phones
            .Select(phone => new PhoneResponse(phone.PhoneNumber, phone.Additional))
            .ToList());
}
