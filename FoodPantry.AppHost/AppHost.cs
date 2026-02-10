var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.FoodPantry_API>("foodpantry-api");

builder.AddProject<Projects.FoodPantry_MostNeeded_WeeklyScrape>("foodpantry-mostneeded-weeklyscrape");

builder.Build().Run();
