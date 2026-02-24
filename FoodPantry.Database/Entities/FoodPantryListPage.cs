using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodPantry.Database.Entities;

public class FoodPantryListPage
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public required Uri Address { get; set; }
    public required SourceScope Scope { get; set; }
    public required string Source { get; set; }
    
    public int FoodPantryId { get; set; }
    [ForeignKey(nameof(FoodPantryId))]
    public required FoodPantry FoodPantry { get; set; }

    public ICollection<FoodPantryNeededItem> FoodPantryNeededItems { get; set; } = [];
}
