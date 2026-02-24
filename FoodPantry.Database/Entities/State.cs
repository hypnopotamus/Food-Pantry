using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace FoodPantry.Database.Entities;

public class State
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required Geometry Border { get; set; }

    public ICollection<City> Cities { get; set; } = [];
    
    [ForeignKey(nameof(Country))]
    public int CountryId { get; set; }
    public required Country Country { get; set; }
}
