using FoodPantry.Database;
using FoodPantry.Database.Entities;
using FoodPantry.MostNeeded.WeeklyScrape.Agent;
using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;
using Microsoft.EntityFrameworkCore;
using DbSourceScope = FoodPantry.Database.Entities.SourceScope;
using SourceScope = FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer.SourceScope;

namespace FoodPantry.MostNeeded.WeeklyScrape;

public class Worker
(
    IServiceScopeFactory scopeFactory,
    ILogger<Worker> logger,
    IHostApplicationLifetime hostApplicationLifetime
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("weekly scrape starting");

        using (var scope = scopeFactory.CreateScope())
        {
            //ideally this would have been a workflow so that parts can be added and removed independently
            //  using a workflow registered as an AIAgent claimed it didn't support chat
            //  ... idfk and the docs don't help (rc1)
            //  update to be a workflow if/when this needs to change e.g. searching the web first for the pages rather than DB stored
            var dbContext = scope.ServiceProvider.GetRequiredService<FoodPantryDbContext>();
            var agent = scope.ServiceProvider.GetRequiredService<IPageScanAgent>();
            var client = scope.ServiceProvider.GetRequiredService<HttpClient>();

            var pages = (
                    await dbContext.FoodPantryListPages
                        .Include(foodPantryListPage => foodPantryListPage.FoodPantry)
                        .ToArrayAsync(cancellationToken)
                )
                .Select(RecordToPage);

            foreach (var page in pages)
            {
                dbContext.FoodPantryNeededItems.RemoveRange
                (
                    dbContext.FoodPantryListPages
                        .Include(foodPantryListPage => foodPantryListPage.FoodPantryNeededItems)
                        .Single(p => p.Id == page.Id)
                        .FoodPantryNeededItems
                );

                await agent.Scan
                (
                    new FetchedPage
                    (
                        await client.GetStringAsync(page.Address, cancellationToken),
                        page.Id,
                        page.PantryName,
                        page.Address,
                        page.Scope,
                        page.Source
                    ),
                    cancellationToken: cancellationToken
                );

                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        logger.LogInformation("weekly scrape finished");

        hostApplicationLifetime.StopApplication();
    }

    private static Page RecordToPage(FoodPantryListPage page) => new
    (
        page.Id,
        page.FoodPantry.Name,
        page.Address,
        RecordToScope(page.Scope),
        page.Source
    );

    private static SourceScope RecordToScope(DbSourceScope scope) => scope switch
    {
        DbSourceScope.Country => SourceScope.Country,
        DbSourceScope.State => SourceScope.State,
        DbSourceScope.City => SourceScope.City,
        _ => throw new ArgumentOutOfRangeException(nameof(scope), scope, null)
    };
}