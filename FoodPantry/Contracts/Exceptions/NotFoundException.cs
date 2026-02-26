namespace FoodPantry.Contracts.Exceptions;

public class NotFoundException<T>(string name) : NotFoundException(name, typeof(T).Name);
public class NotFoundException(string name, string typeName) : Exception($"{name} (${typeName}) not found");