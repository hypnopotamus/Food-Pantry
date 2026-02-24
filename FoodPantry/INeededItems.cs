using FoodPantry.Contracts;

namespace FoodPantry;

public interface INeededItems
{
    Task<FoodPantryNeededItem[]> NeededItems(UserLocation location);
}