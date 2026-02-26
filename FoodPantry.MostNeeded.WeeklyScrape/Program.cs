using FoodPantry;
using FoodPantry.Database.Extensions;
using FoodPantry.MostNeeded.WeeklyScrape;
using FoodPantry.MostNeeded.WeeklyScrape.Agent;
using OllamaSharp;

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
//Do not use this unless this gets fixed, use swagger UI to manually enter the food pantry needed items.
//none of the models listen to their instructions when run locally (i7 ultra 155H, 16gb ram, intel arc integrated gpu) and will produce lists of needed items that are not at all grounded in the page content.
//  sometimes going so far as to add items to the list that food pantries explicitly DO NOT want e.g. "fresh produce"
//  gemini flat refuses to create lists, even in the face of an explicit instruction "give me the information in a numbered list" which I take as a sign that this is an ill-suited task for an LLM
//models tried (q_4_k_m):
//- llama3.1:8b
//- mistral:7b
//- qwen3.1:7b
//- qwen3:0.6b
//- qwen3:1.7b
//- qwen3:4b
//- qwen2.5-coder:7B
builder.Services.AddChatClient(new OllamaApiClient(httpClient, "llama3.1:8b"));

var host = builder.Build();
host.Run();