

using server.Pantree.Models.DataModels;

namespace server.Pantree.Models.RecipeModels;

public class Ingredient
{

    public Guid Id { get; set; }
    public String Name { get; set; } = "";
    public Guid IngrediantTypeId { get; set; }
    public LookupItem IngredientType { get; set; }
    public Guid MeasurementTypeId { get; set; }
    public LookupItem MeasurementType { get; set; }
    public Guid StorageTypeId { get; set; }
    public LookupItem StorageType { get; set; }
    public int ShelfLife { get; set; }
    public String Description { get; set; } = "";
    public string? ImageUrl { get; set; }
}