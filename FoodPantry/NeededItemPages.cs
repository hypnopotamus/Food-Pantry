using FoodPantry.Contracts.Exceptions;
using FoodPantry.Database;
using FoodPantry.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodPantry;

public class NeededItemPages(FoodPantryDbContext dbContext) : INeededItemPages
{
    public async IAsyncEnumerator<INeededItemPage> GetAsyncEnumerator(CancellationToken cancellationToken)
    {
        var pages = NeededItemPage.WithReferences(dbContext.FoodPantryListPages)
            .AsAsyncEnumerable()
            .WithCancellation(cancellationToken);

        await foreach (var page in pages)
        {
            yield return new NeededItemPage(page, dbContext);
        }
    }

    public async Task AddCityPage(string cityName, string pantryName, Uri pageAddress)
    {
        var city = await dbContext.Cities.FirstOrDefaultAsync(c => c.Name == cityName);
        if (city == null)
        {
            throw new CityNotFoundException(cityName);
        }

        await dbContext.FoodPantryListPages.AddAsync
        (
            new FoodPantryListPage
            {
                City = city,
                Address = pageAddress,
                FoodPantry = await GetOrCreateFoodPantry(pantryName),
            }
        );

        await dbContext.SaveChangesAsync();
    }

    public async Task AddStatePage(string stateName, string pantryName, Uri pageAddress)
    {
        var state = await dbContext.States.FirstOrDefaultAsync(s => s.Name == stateName);
        if (state == null)
        {
            throw new StateNotFoundException(stateName);
        }

        await dbContext.FoodPantryListPages.AddAsync
        (
            new FoodPantryListPage
            {
                State = state,
                Address = pageAddress,
                FoodPantry = await GetOrCreateFoodPantry(pantryName),
            }
        );

        await dbContext.SaveChangesAsync();
    }

    public async Task AddCountryPage(string countryName, string pantryName, Uri pageAddress)
    {
        var country = await dbContext.Countries.FirstOrDefaultAsync(c => c.Name == countryName);
        if (country == null)
        {
            throw new CountryNotFoundException(countryName);
        }

        await dbContext.FoodPantryListPages.AddAsync
        (
            new FoodPantryListPage
            {
                Country = country,
                Address = pageAddress,
                FoodPantry = await GetOrCreateFoodPantry(pantryName),
            }
        );

        await dbContext.SaveChangesAsync();
    }

    public async Task<INeededItemPage> GetPage(string pantryName, Uri uri)
    {
        var page = await NeededItemPage.WithReferences(dbContext.FoodPantryListPages)
            .Where(p => p.Address == uri && p.FoodPantry.Name == pantryName)
            .FirstOrDefaultAsync();

        return page is not null ? new NeededItemPage(page, dbContext) : throw new PageNotFoundException(pantryName, uri);
    }

    private async Task<Database.Entities.FoodPantry> GetOrCreateFoodPantry(string pantryName) =>
        await dbContext.FoodPantries.FirstOrDefaultAsync(p => p.Name == pantryName)
        ?? dbContext.FoodPantries.Add(new Database.Entities.FoodPantry { Name = pantryName }).Entity;
}