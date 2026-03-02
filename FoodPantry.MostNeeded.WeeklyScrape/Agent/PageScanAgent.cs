using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;
using Microsoft.Extensions.AI;

namespace FoodPantry.MostNeeded.WeeklyScrape.Agent;

public class PageScanAgent(ILoggerFactory loggerFactory, IChatClient chat) : IPageScanAgent
{
    private record NeededItemList(string[] Items);

    public async Task Scan(FetchedPage page, CancellationToken cancellationToken)
    {
        var agent = new ChatClientBuilder(chat)
                .UseOpenTelemetry(configure: otel => otel.EnableSensitiveData = true)
                .UseLogging(loggerFactory)
                .UseFunctionInvocation(loggerFactory)
                .BuildAIAgent();

        var result = await agent.RunAsync<NeededItemList>
        (
            $"""
             here is a markdown page that contains information about a food pantry:
             ```md
             {page.Content}
             ```

             somewhere in the page there is a list of needed items
             the list will likely be labelled with a header containing words like "top" or "needed" or "most"
             only include items that are identified in the page
             
             extract the list of needed items
             """,
            cancellationToken: cancellationToken
        );

        page.Page.AddRange(result.Result.Items.Select(i => i.ToLowerInvariant()));
    }
}