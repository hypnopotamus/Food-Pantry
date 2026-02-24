using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodPantry.Database.Entities;

public class FoodPantry
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<FoodPantryListPage> FoodPantryListPages { get; set; } = [];
    public ICollection<FoodPantryNeededItem> FoodPantryNeededItems { get; set; } = [];
}
