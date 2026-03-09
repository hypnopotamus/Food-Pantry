var builder = DistributedApplication.CreateBuilder(args);

var dbHost = builder.AddSqlServer("db")
    .WithEndpoint("tcp", tcp =>
    {
        tcp.IsProxied = false;
        tcp.Port = 1433;
        tcp.UriScheme = "tcp";
    })
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);
var db = dbHost.AddDatabase("FoodPantry");

var tools = builder.AddExecutable(
    "tools",
    "dotnet",
    "..",
    "tool", "restore"
);
var migration = builder.AddExecutable(
        "db-migration",
        "dotnet",
        Path.GetDirectoryName(new Projects.FoodPantry_Database_Migrations().ProjectPath) ?? throw new InvalidOperationException(),
        "ef", "database", "update", "--no-build"
    )
    .WaitForCompletion(tools)
    .WaitFor(db)
    .WithReference(db)
    .WithArgs(context =>
    {
        context.Resource.TryGetAnnotationsOfType<ResourceRelationshipAnnotation>(out var references);
        var dbReference = (IResourceWithConnectionString)(references ?? [])
            .Single(r => r is { Type: "Reference", Resource: IResourceWithConnectionString { Name: "FoodPantry" } })
            .Resource;

        context.Args.Add("--connection");
        context.Args.Add(dbReference.ConnectionStringExpression);
    });

builder.AddViteApp("frontend", "../FoodPantry.Frontend");
builder.AddViteApp("storybook", "../FoodPantry.Frontend", "storybook")
    .WithExplicitStart();
builder.AddProject<Projects.FoodPantry_API>("foodpantry-api")
    .WaitFor(db)
    .WithReference(db)
    .WaitForCompletion(migration);
builder.AddProject<Projects.FoodPantry_MostNeeded_WeeklyScrape>("foodpantry-mostneeded-weeklyscrape")
    .WithExplicitStart()
    .WaitFor(db)
    .WithReference(db)
    .WaitForCompletion(migration);

builder.Build().Run();