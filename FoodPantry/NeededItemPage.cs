using FoodPantry.Contracts.Exceptions;
using FoodPantry.Database;
using FoodPantry.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace FoodPantry;

public class NeededItemPage(FoodPantryListPage record, FoodPantryDbContext dbContext) : INeededItemPage
{
    public Uri Address => record.Address;
    public string PantryName => record.FoodPantry.Name;

    public void Clear() => dbContext.FoodPantryNeededItems
        .RemoveRange(record.FoodPantryNeededItems);

    public void AddRange(params IEnumerable<string> items) => dbContext.FoodPantryNeededItems
        .AddRange
        (
            items.Select
            (name => new FoodPantryNeededItem
                {
                    FoodPantry = record.FoodPantry,
                    FoodPantryListPage = record,
                    Name = name
                }
            )
        );

    public void Remove(string name)
    {
        var item = record.FoodPantryNeededItems.FirstOrDefault(i => i.Name == name);

        if (item is null) throw new ItemNotFoundException(name);

        record.FoodPantryNeededItems.Remove(item);
    }

    public static IQueryable<FoodPantryListPage> WithReferences(IQueryable<FoodPantryListPage> pages) => pages
        .Include(p => p.FoodPantry)
        .Include(p => p.FoodPantryNeededItems);

    public IEnumerator<string> GetEnumerator() => record.FoodPantryNeededItems.Select(i => i.Name).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}