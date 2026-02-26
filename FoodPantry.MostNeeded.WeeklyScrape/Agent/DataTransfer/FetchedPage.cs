namespace FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

public record FetchedPage(string Content, INeededItemPage Page);