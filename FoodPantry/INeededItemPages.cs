namespace FoodPantry;

public interface INeededItemPages : IAsyncEnumerable<INeededItemPage>
{
    Task AddCityPage(string cityName, string pantryName, Uri pageAddress);
    Task AddStatePage(string stateName, string pantryName, Uri pageAddress);
    Task AddCountryPage(string countryName, string pantryName, Uri pageAddress);
    Task<INeededItemPage> GetPage(string pantryName, Uri uri);
}