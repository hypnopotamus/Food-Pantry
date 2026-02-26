using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoodPantry.API.Contracts;

[JsonPolymorphic(UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization)]
[JsonDerivedType(typeof(GeoLocation), typeDiscriminator: "geo")]
[JsonDerivedType(typeof(AddressLocation), typeDiscriminator: "address")]
public abstract record Location
{
    public static bool TryParse(string? value, out Location? result) =>
        (result = value == null ? null : JsonSerializer.Deserialize<Location>(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })) != null;
};
public record GeoLocation(double Latitude, double Longitude) : Location;
public record AddressLocation(string City, string State, string Country) : Location;