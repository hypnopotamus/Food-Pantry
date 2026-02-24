namespace FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

public record Page
(
    int Id,
    string PantryName,
    Uri Address,
    SourceScope Scope,
    string Source
);