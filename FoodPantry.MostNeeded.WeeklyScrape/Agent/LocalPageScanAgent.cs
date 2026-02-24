using FoodPantry.Database;
using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Text.Json;
using FoodPantry.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodPantry.MostNeeded.WeeklyScrape.Agent;

public class LocalPageScanAgent(ILogger<LocalPageScanAgent> logger, FoodPantryDbContext dbContext) : IPageScanAgent
{
    private readonly AIAgent _agent = AgentFactory(logger, dbContext);

    public async Task Scan(FetchedPage page, CancellationToken cancellationToken)
    {
        await _agent.RunAsync(JsonSerializer.Serialize(page), cancellationToken: cancellationToken);
    }

    private static ChatClientAgent AgentFactory(ILogger<LocalPageScanAgent> logger, FoodPantryDbContext dbContext)
    {
        IChatClient chat = new OllamaApiClient("http://localhost:11434", "qwen3:4b");

        return chat.AsAIAgent
        (
            instructions: """
                          context:
                            you will receive the contents of a webpage that is supposed to list the most needed items of a food pantry.
                            along with page you will receive the name of the food pantry and where it is applicable (city, state, country + the name of that city, state, or country).
                          role:
                            you will read the page contents, extra the list of most needed items, then save that list into SQL database along with the pantry name and the applicable scope.
                            if there is no list to be found in the page then save an empty list and log an error.
                          """,
            tools:
            [
                AIFunctionFactory.Create
                (
                    (int pageId, params string[] items) =>
                    {
                        var neededItemPage = dbContext.FoodPantryListPages
                            .Include(p => p.FoodPantry)
                            .Single(p => p.Id == pageId);

                        dbContext.FoodPantryNeededItems.AddRange
                        (
                            items.Select
                            (
                                name => new FoodPantryNeededItem
                                {
                                    FoodPantry = neededItemPage.FoodPantry,
                                    FoodPantryListPage = neededItemPage,
                                    Name = name
                                }
                            )
                        );
                    },
                    "saveNeededItems",
                    "saves the found list of needed items to the database using the page ID to associate items to the page read and the food pantry that needs those items"
                ),
                AIFunctionFactory.Create
                (
                    (string source, string pantryName, Uri address) => logger.LogError(
                        "{address} yielded no results for most needed items for {pantryName} - {source}", address,
                        pantryName, source),
                    "logError",
                    "log an error message the most needed item data was not present in the page as expected"
                )
            ]
        );
    }
}