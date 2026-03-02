using FoodPantry.MostNeeded.WeeklyScrape.Agent.DataTransfer;
using Markdig;
using Markdig.Syntax;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace FoodPantry.MostNeeded.WeeklyScrape.Agent;

public class PageScanAgent(ILoggerFactory loggerFactory, IChatClient chat) : IPageScanAgent
{
    private record NeededItemList(string[] Items);

    public async Task Scan(FetchedPage page, CancellationToken cancellationToken)
    {
        var markdown = Markdown.Parse(page.Content);
        var headers = markdown.Descendants<HeadingBlock>().Select(h => new string(page.Content.AsSpan()[h.Span.Start..(h.Span.End + 1)]));

        var agent = new ChatClientBuilder(chat)
                .UseOpenTelemetry(configure: otel => otel.EnableSensitiveData = true)
                .UseLogging(loggerFactory)
                .UseFunctionInvocation(loggerFactory)
                .BuildAIAgent();

        var result = await agent.RunAsync<NeededItemList>
        (
            $"""
             here is an html page that contains information about a food pantry:
             ```html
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