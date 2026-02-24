using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace FoodPantry.Database.Entities;

public class City
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required Point Location { get; set; }
    
    [ForeignKey(nameof(State))]
    public int StateId { get; set; }
    public required State State { get; set; }
}
