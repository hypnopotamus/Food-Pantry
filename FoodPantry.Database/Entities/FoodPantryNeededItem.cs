using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodPantry.Database.Entities;

public class FoodPantryNeededItem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public int FoodPantryId { get; set; }
    [ForeignKey(nameof(FoodPantryId))]
    public required FoodPantry FoodPantry { get; set; }
    
    public int FoodPantryListPageId { get; set; }
    [ForeignKey(nameof(FoodPantryListPageId))]
    public required FoodPantryListPage FoodPantryListPage { get; set; }
    
    //todo: rename
    public DateTime LastWrittenUtc { get; set; }
}
