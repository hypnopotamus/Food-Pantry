using FoodPantry.Database.Extensions;
using FoodPantry.MostNeeded.WeeklyScrape;
using FoodPantry.MostNeeded.WeeklyScrape.Agent;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpClient();
builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<IPageScanAgent, LocalPageScanAgent>();
builder.Services.AddFoodPantryDbContext
(
    builder.Configuration.GetConnectionString("FoodPantry") ?? throw new InvalidOperationException()
);

var host = builder.Build();
host.Run();