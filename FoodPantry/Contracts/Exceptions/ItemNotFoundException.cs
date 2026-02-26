namespace FoodPantry.Contracts.Exceptions;

public class ItemNotFoundException(string name) : NotFoundException<Database.Entities.FoodPantryNeededItem>(name);