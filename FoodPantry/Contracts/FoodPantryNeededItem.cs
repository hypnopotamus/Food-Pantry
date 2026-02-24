namespace FoodPantry.Contracts;

public record FoodPantryNeededItem
(
    string Name,
    FoodPantry[] Sources
);