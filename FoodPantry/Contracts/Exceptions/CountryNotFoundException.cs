using FoodPantry.Database.Entities;

namespace FoodPantry.Contracts.Exceptions;

public class CountryNotFoundException(string country) : NotFoundException<Country>(country);