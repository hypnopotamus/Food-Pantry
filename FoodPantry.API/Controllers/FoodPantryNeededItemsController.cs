using Bogus;
using FoodPantry.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodPantry.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FoodPantryNeededItemsController : ControllerBase
{
    //todo: implement stub
    [HttpGet]
    public async IAsyncEnumerable<FoodPantryNeededItem> GetNeededItems([FromQuery] Location location)
    {
        await Task.CompletedTask;

        foreach (var item in FakeItemFactory().Take(20))
        {
            yield return item;
        }
    }

    private static IEnumerable<FoodPantryNeededItem> FakeItemFactory()
    {
        var faker = new Faker();
        using var pantries = FakePantryFactory().GetEnumerator();
        pantries.MoveNext();

        while (true)
        {
            var pantryOne = pantries.Current;
            yield return new FoodPantryNeededItem(faker.Commerce.ProductName(), [pantries.Current]);
            pantries.MoveNext();
            yield return new FoodPantryNeededItem(faker.Commerce.ProductName(), [pantryOne, pantries.Current]);
        }
    }

    private static IEnumerable<Contracts.FoodPantry> FakePantryFactory()
    {
        var faker = new Faker();
        var pantries = new List<Contracts.FoodPantry>
        {
            new(faker.Company.CompanyName(), new Uri(faker.Internet.Url())),
            new(faker.Company.CompanyName(), new Uri(faker.Internet.Url())),
            new(faker.Company.CompanyName(), new Uri(faker.Internet.Url()))
        };

        while (true)
        {
            foreach (var pantry in pantries)
            {
                yield return pantry;
            }
        }
    }
}