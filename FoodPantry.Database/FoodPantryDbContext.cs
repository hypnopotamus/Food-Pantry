using Microsoft.EntityFrameworkCore;
using FoodPantry.Database.Entities;
using FoodPantryEntity = FoodPantry.Database.Entities.FoodPantry;

namespace FoodPantry.Database;

public class FoodPantryDbContext : DbContext
{
    public FoodPantryDbContext(DbContextOptions<FoodPantryDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoodPantryEntity> FoodPantries { get; set; }
    public DbSet<FoodPantryListPage> FoodPantryListPages { get; set; }
    public DbSet<FoodPantryNeededItem> FoodPantryNeededItems { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<City> Cities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FoodPantryEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.HasMany(e => e.FoodPantryListPages)
                .WithOne(e => e.FoodPantry)
                .HasForeignKey(e => e.FoodPantryId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.FoodPantryNeededItems)
                .WithOne(e => e.FoodPantry)
                .HasForeignKey(e => e.FoodPantryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FoodPantryListPage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Address).IsRequired();
            entity.HasMany(e => e.FoodPantryNeededItems)
                .WithOne(e => e.FoodPantryListPage)
                .HasForeignKey(e => e.FoodPantryListPageId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Country)
                .WithMany()
                .HasForeignKey(e => e.CountryId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.State)
                .WithMany()
                .HasForeignKey(e => e.StateId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.City)
                .WithMany()
                .HasForeignKey(e => e.CityId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<FoodPantryNeededItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.LastWrittenUtc)
                .HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(e => e.FoodPantryId);
            entity.HasOne(e => e.FoodPantry)
                .WithMany(e => e.FoodPantryNeededItems)
                .HasForeignKey(e => e.FoodPantryId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.FoodPantryListPage)
                .WithMany(e => e.FoodPantryNeededItems)
                .HasForeignKey(e => e.FoodPantryListPageId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Border).IsRequired();
            entity.HasMany(e => e.States)
                .WithOne(e => e.Country)
                .HasForeignKey(e => e.CountryId);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Border).IsRequired();
            entity.HasMany(e => e.Cities)
                .WithOne(e => e.State)
                .HasForeignKey(e => e.StateId);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Location).IsRequired();
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateLastWrittenUtc();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        UpdateLastWrittenUtc();
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void UpdateLastWrittenUtc()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<FoodPantryNeededItem>())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                entry.Entity.LastWrittenUtc = now;
            }
        }
    }
}
