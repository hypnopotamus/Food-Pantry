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
builder.Services.AddChatClient(new OllamaApiClient(httpClient, "qwen3:1.7b"));

var host = builder.Build();
host.Run();