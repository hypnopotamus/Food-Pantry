namespace FoodPantry.API.Contracts;

public record FoodPantryNeededItem
(
    string Name,
    FoodPantry[] Sources
);