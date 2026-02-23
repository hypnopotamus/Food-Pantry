using System.Text.Json.Serialization;

namespace FoodPantry.API.Contracts;

[JsonPolymorphic(UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization)]
[JsonDerivedType(typeof(GeoLocation), typeDiscriminator: "geo")]
[JsonDerivedType(typeof(PostCodeLocation), typeDiscriminator: "postcode")]
[JsonDerivedType(typeof(AddressLocation), typeDiscriminator: "address")]
public record Location;

public record GeoLocation(double Latitude, double Longitude) : Location;

public record PostCodeLocation(int PostalCode) : Location;

public record AddressLocation(string City, string State, string Country) : Location;