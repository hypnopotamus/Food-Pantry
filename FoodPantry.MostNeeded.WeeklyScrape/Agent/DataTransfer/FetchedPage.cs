namespace FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

public record FetchedPage(
    string Content,
    int Id,
    string PantryName,
    Uri Address,
    SourceScope Scope,
    string Source
) : Page
(
    Id,
    PantryName,
    Address,
    Scope,
    Source
);