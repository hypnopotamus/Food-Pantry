using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodPantry.Database.Entities;

public class FoodPantryListPage
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public required Uri Address { get; set; }

    public SourceScope Scope => this switch
    {
        { CountryId: not null } => SourceScope.Country,
        { StateId: not null } => SourceScope.State,
        { CityId: not null } => SourceScope.City,
        _ => throw new InvalidOperationException(),
    };

    public int FoodPantryId { get; set; }
    [ForeignKey(nameof(FoodPantryId))] public required FoodPantry FoodPantry { get; set; }

    public int? CountryId { get; set; }
    [ForeignKey(nameof(CountryId))] public Country? Country { get; set; }

    public int? StateId { get; set; }
    [ForeignKey(nameof(StateId))] public State? State { get; set; }

    public int? CityId { get; set; }
    [ForeignKey(nameof(CityId))] public City? City { get; set; }

    public ICollection<FoodPantryNeededItem> FoodPantryNeededItems { get; set; } = [];
}