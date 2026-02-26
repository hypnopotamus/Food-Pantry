using FoodPantry.Database.Entities;

namespace FoodPantry.Contracts.Exceptions;

public class PageNotFoundException(string pantryName, Uri uri) : NotFoundException<FoodPantryListPage>($"{pantryName}:{uri}");