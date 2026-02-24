namespace FoodPantry.Contracts;

public abstract record UserLocation;

public record GeoLocation(double Latitude, double Longitude) : UserLocation;

public record AddressLocation(string City, string State, string Country) : UserLocation;