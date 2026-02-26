using FoodPantry.Contracts;
using FoodPantry.Database;
using FoodPantry.Database.Entities;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.Linq.Expressions;
using FoodPantryNeededItem = FoodPantry.Contracts.FoodPantryNeededItem;

namespace FoodPantry;

public class UserLocationNeededItems(FoodPantryDbContext dbContext) : INeededItems
{
    public async Task<FoodPantryNeededItem[]> NeededItems(UserLocation location)
    {
        var (city, state, country) = await ClosestLocations(location);
        var cityNeededItems = await NeededItems(city);
        var stateNeededItems = await NeededItems(state);
        var countryNeededItems = await NeededItems(country);

        return RecordToContract([..cityNeededItems, ..stateNeededItems, ..countryNeededItems]);
    }

    private async Task<(City? city, State? state, Country? country)> ClosestLocations(UserLocation location) =>
        location switch
        {
            AddressLocation l => await ClosestLocations(l),
            GeoLocation l => await ClosestLocations(l),
            _ => (null, null, null)
        };

    private async Task<(City? city, State? state, Country? country)> ClosestLocations(GeoLocation location)
    {
        var point = new Point(location.Longitude, location.Latitude) { SRID = 4326 };
        var city = await dbContext.Cities
            .OrderBy(c => c.Location.Distance(point))
            .FirstAsync();
        var state = await dbContext.States
            .OrderByDescending(c => c.Border.Contains(point))
            .ThenBy(c => c.Border.Distance(point))
            .FirstAsync();
        var country = await dbContext.Countries
            .OrderByDescending(c => c.Border.Contains(point))
            .ThenBy(c => c.Border.Distance(point))
            .FirstAsync();

        return (city, state, country);
    }

    private async Task<(City? city, State? state, Country? country)> ClosestLocations(AddressLocation location)
    {
        var city = await dbContext.Cities.SingleOrDefaultAsync(c => c.Name == location.City);
        var state = await dbContext.States.SingleOrDefaultAsync(c => c.Name == location.State);
        var country = await dbContext.Countries.SingleOrDefaultAsync(c => c.Name == location.Country);

        return (city, state, country);
    }

    private Task<Database.Entities.FoodPantryNeededItem[]> NeededItems(City? location) =>
        NeededItems(location, i => i.FoodPantryListPage.City == location);
    private Task<Database.Entities.FoodPantryNeededItem[]> NeededItems(State? location) =>
        NeededItems(location, i => i.FoodPantryListPage.State == location);
    private Task<Database.Entities.FoodPantryNeededItem[]> NeededItems(Country? location) =>
        NeededItems(location, i => i.FoodPantryListPage.Country == location);

    private async Task<Database.Entities.FoodPantryNeededItem[]> NeededItems<T>(T? location, Expression<Func<Database.Entities.FoodPantryNeededItem, bool>> predicate)
    {
        if (location is null) return [];

        return await dbContext.FoodPantryNeededItems
            .Include(i => i.FoodPantry)
            .Include(i => i.FoodPantryListPage)
            .Where(predicate)
            .ToArrayAsync();
    }

    private static FoodPantryNeededItem[] RecordToContract(IEnumerable<Database.Entities.FoodPantryNeededItem> records) =>
        records
            .GroupBy(r => r.Name)
            .Select(g => new FoodPantryNeededItem(
                g.Key,
                g.Select(i => new Contracts.FoodPantry(
                        i.FoodPantry.Name,
                        i.FoodPantryListPage.Address
                    ))
                    .DistinctBy(f => f.Website)
                    .ToArray()
            ))
            .ToArray();
}