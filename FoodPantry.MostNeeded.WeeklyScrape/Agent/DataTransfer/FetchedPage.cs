namespace FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

public record FetchedPage(
    string Content,
    int Id,
    string PantryName,
    Uri Address
) : Page
(
    Id,
    PantryName,
    Address
);