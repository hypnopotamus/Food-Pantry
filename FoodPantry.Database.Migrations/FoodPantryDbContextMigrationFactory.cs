using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodPantry.Database.Migrations;

public class FoodPantryDbContextMigrationFactory : IDesignTimeDbContextFactory<FoodPantryDbContext>
{
    public FoodPantryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodPantryDbContext>();
        foreach (var a in args) Console.WriteLine(a);
        optionsBuilder.UseSqlServer(sql => sql.MigrationsAssembly(typeof(FoodPantryDbContextMigrationFactory).Assembly).UseNetTopologySuite());

        return new FoodPantryDbContext(optionsBuilder.Options);
    }
}