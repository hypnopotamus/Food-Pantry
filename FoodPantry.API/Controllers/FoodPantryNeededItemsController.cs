using FoodPantry.API.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using FoodPantry.Database;
using FoodPantryNeededItem = FoodPantry.API.Contracts.FoodPantryNeededItem;

namespace FoodPantry.API.Controllers;

//todo auth, if this ever gets hosted anywhere
[Route("api/[controller]")]
[ApiController]
public class FoodPantryNeededItemsController(INeededItems neededItems, INeededItemPages pages, FoodPantryDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<FoodPantryNeededItem>> GetNeededItems([FromQuery] Location location) =>
        ItemsToContract
        (
            await neededItems.NeededItems
            (
                location switch
                {
                    AddressLocation address =>
                        new FoodPantry.Contracts.AddressLocation(address.City, address.State, address.Country),
                    GeoLocation geo =>
                        new FoodPantry.Contracts.GeoLocation(geo.Latitude, geo.Longitude),
                    _ => throw new ArgumentOutOfRangeException(nameof(location))
                }
            )
        );

    //todo: here down needs admin
    [HttpPost("pages/cities/{city}/{pantryName}")]
    public async Task AddCityNeededItemsPage([FromBody] Uri page, string pantryName, string city)
    {
        await pages.AddCityPage(city, pantryName, page);
    }

    [HttpPost("pages/states/{state}/{pantryName}")]
    public async Task AddStateNeededItemsPage([FromBody] Uri page, string pantryName, string state)
    {
        await pages.AddStatePage(state, pantryName, page);
    }

    [HttpPost("pages/countries/{country}/{pantryName}")]
    public async Task AddCountryNeededItemsPage([FromBody] Uri page, string pantryName, string country)
    {
        await pages.AddCountryPage(country, pantryName, page);
    }

    [HttpGet("pages/{pantryName}/{address}/items")]
    public async Task<IEnumerable<string>> GetPageNeededItems(string pantryName, string address)
    {
        var page = await pages.GetPage(pantryName, new Uri(WebUtility.UrlDecode(address)));

        return page;
    }

    [HttpDelete("pages/{pantryName}/{address}/items/{name}")]
    public async Task DeletePageNeededItem(string pantryName, string address, string name)
    {
        var page = await pages.GetPage(pantryName, new Uri(WebUtility.UrlDecode(address)));
        page.Remove(name);

        await dbContext.SaveChangesAsync();
    }

    [HttpPost("pages/{pantryName}/{address}/items")]
    public async Task AddPageNeededItem(string pantryName, string address, [FromBody] string name)
    {
        var page = await pages.GetPage(pantryName, new Uri(WebUtility.UrlDecode(address)));
        page.AddRange(name);

        await dbContext.SaveChangesAsync();
    }

    private static IEnumerable<FoodPantryNeededItem> ItemsToContract
    (
        IEnumerable<FoodPantry.Contracts.FoodPantryNeededItem> items
    ) => items.Select(i => new FoodPantryNeededItem(i.Name, PantriesToContract(i.Sources)));

    private static Contracts.FoodPantry[] PantriesToContract
    (
        IEnumerable<FoodPantry.Contracts.FoodPantry> pantries
    ) => pantries.Select(p => new Contracts.FoodPantry(p.Name, p.Website)).ToArray();
}