using FoodPantry.Database.Entities;

namespace FoodPantry.Contracts.Exceptions;

public class StateNotFoundException(string state) : NotFoundException<State>(state);