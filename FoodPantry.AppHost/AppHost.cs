var builder = DistributedApplication.CreateBuilder(args);

builder.AddViteApp("frontend", "../FoodPantry.Frontend");
builder.AddProject<Projects.FoodPantry_API>("foodpantry-api");
builder.AddProject<Projects.FoodPantry_MostNeeded_WeeklyScrape>("foodpantry-mostneeded-weeklyscrape");

builder.Build().Run();
