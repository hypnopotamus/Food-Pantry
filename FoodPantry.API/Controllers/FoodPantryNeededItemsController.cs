using FoodPantry.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodPantry.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FoodPantryNeededItemsController(INeededItems neededItems) : ControllerBase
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

    private static IEnumerable<FoodPantryNeededItem> ItemsToContract
    (
        IEnumerable<FoodPantry.Contracts.FoodPantryNeededItem> items
    ) => items.Select(i => new FoodPantryNeededItem(i.Name, PantriesToContract(i.Sources)));

    private static Contracts.FoodPantry[] PantriesToContract
    (
        IEnumerable<FoodPantry.Contracts.FoodPantry> pantries
    ) => pantries.Select(p => new Contracts.FoodPantry(p.Name, p.Website)).ToArray();
}