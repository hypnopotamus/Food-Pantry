namespace FoodPantry;

public interface INeededItemPage : IEnumerable<string>
{
    Uri Address { get; }
    string PantryName { get; }

    void Clear();
    void AddRange(params IEnumerable<string> items);
    void Remove(string name);
}