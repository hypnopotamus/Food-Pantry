using FoodPantry.Database.Entities;

namespace FoodPantry.Contracts.Exceptions;

public class CityNotFoundException(string city) : NotFoundException<City>(city);