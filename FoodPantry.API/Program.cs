using FoodPantry;
using FoodPantry.API.Middleware;
using FoodPantry.Database.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<INeededItems, UserLocationNeededItems>();
builder.Services.AddScoped<INeededItemPages, NeededItemPages>();
builder.Services.AddFoodPantryDbContext
(
    builder.Configuration.GetConnectionString("FoodPantry") ?? throw new InvalidOperationException()
);

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.MapControllers();
app.UseMiddleware<NotFoundResponseMiddleware>();

app.Run();
