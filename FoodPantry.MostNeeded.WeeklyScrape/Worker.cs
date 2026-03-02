using FoodPantry.Database;
using FoodPantry.MostNeeded.WeeklyScrape.Agent;
using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;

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
            var pages = scope.ServiceProvider.GetRequiredService<INeededItemPages>();
            var agent = scope.ServiceProvider.GetRequiredService<IPageScanAgent>();
            var client = scope.ServiceProvider.GetRequiredService<HttpClient>();
            var dbContext = scope.ServiceProvider.GetRequiredService<FoodPantryDbContext>();
            //var htmlToMarkdown = new ReverseMarkdown.Converter(new ReverseMarkdown.Config { UnknownTags = ReverseMarkdown.Config.UnknownTagsOption.Drop });

            await foreach (var page in pages)
            {
                page.Clear();

                await agent.Scan
                (
                    new FetchedPage
                    (
                        //htmlToMarkdown.Convert(await client.GetStringAsync(page.Address, cancellationToken)),
                        await client.GetStringAsync(page.Address, cancellationToken),
                        page
                    ),
                    cancellationToken: cancellationToken
                );

                //todo: refactor so that saving can be done after each page rather than after all pages, mitigate risk of all or nothing success/failures
                //await dbContext.SaveChangesAsync(cancellationToken);
                //less than ideal to not be able to save after every page
                //but the async foreach leaves a data reader open
                //as a PoC this is probably fine... and there's a bigger problem that the AI can't accurately read the pages and, in fact, just makes the list up every time
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        logger.LogInformation("weekly scrape finished");

        hostApplicationLifetime.StopApplication();
    }
}