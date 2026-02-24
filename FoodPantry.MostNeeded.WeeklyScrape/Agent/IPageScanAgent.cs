using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

namespace FoodPantry.MostNeeded.WeeklyScrape.Agent;

public interface IPageScanAgent
{
    Task Scan(FetchedPage page, CancellationToken cancellationToken);
}