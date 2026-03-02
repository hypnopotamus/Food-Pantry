using FoodPantry;
using FoodPantry.Database.Extensions;
using FoodPantry.MostNeeded.WeeklyScrape;
using FoodPantry.MostNeeded.WeeklyScrape.Agent;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults().Services
    .AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddMeter("*Microsoft.Agents.AI")
    )
    .WithTracing(tracing => tracing
        .AddSource("*Microsoft.Extensions.AI")
        .AddSource("*Microsoft.Extensions.Agents*")
    );
builder.Services.AddHttpClient();
builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<IPageScanAgent, PageScanAgent>();
builder.Services.AddScoped<INeededItemPages, NeededItemPages>();
builder.Services.AddFoodPantryDbContext
(
    builder.Configuration.GetConnectionString("FoodPantry") ?? throw new InvalidOperationException()
);

var httpClient = new HttpClient();
httpClient.BaseAddress = new Uri("http://localhost:11434");
httpClient.Timeout = TimeSpan.FromMinutes(30);
//Do not use ollama unless this gets fixed, use swagger UI to manually enter the food pantry needed items or a paid hosted agent
//  - gpt5 mini parses the list out just fine, it doesn't infer sub items but it at least doesn't just make shit up and doesn't completely miss items
//    (on one test page it got all the top level list items, no extraction from list item content => good enough).
//none of the models listen to their instructions when run locally (i7 ultra 155H, 16gb ram, intel arc integrated gpu) and will produce lists of needed items that are not at all grounded in the page content.
//  sometimes going so far as to add items to the list that food pantries explicitly DO NOT want e.g. "fresh produce"
//models tried (q_4_k_m):
//- llama3.1:8b
//- mistral:7b
//- qwen3.1:7b
//- qwen3:0.6b
//- qwen3:1.7b
//- qwen3:4b
//- qwen2.5-coder:7B
//  idk, maybe ollama is making other automatic choices that are limiting the llms' ability figure out the list
//    like if the context window is being manipulated in a way that cuts the page content out of the visible content to the model
//    it doesn't seem like 14km should be making the models such complete trash on its own...
//builder.Services.AddChatClient(new OllamaApiClient(httpClient, "llama3.1:8b"));
builder.Services.AddChatClient
(
    new OpenAIClient(builder.Configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey required"))
        .GetChatClient("gpt-5-mini")
        .AsIChatClient()
);

var host = builder.Build();
host.Run();