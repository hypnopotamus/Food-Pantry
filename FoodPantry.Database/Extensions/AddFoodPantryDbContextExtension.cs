using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FoodPantry.Database.Extensions;

public static class AddFoodPantryDbContextExtension
{
    public static IServiceCollection AddFoodPantryDbContext(this IServiceCollection services, string connectionString)
        => services.AddDbContext<FoodPantryDbContext>(options => options.UseSqlServer(connectionString, server => server.UseNetTopologySuite()));
}