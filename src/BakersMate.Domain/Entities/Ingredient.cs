namespace BakersMate.Domain.Entities;

public class Ingredient
{
    public Guid Id { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Flour, Liquid, Fat, Sugar, Salt, Leavening, Dairy, Eggs, Other
    public string DefaultUnit { get; set; } = string.Empty; // grams, ml, each, tsp, tbsp, cups
    public bool IsSystemIngredient { get; set; } = true; // True for common ingredients, false for user-created
    public DateTime CreatedDate { get; set; }

    // Navigation Properties
    public ICollection<ProductIngredient> ProductIngredients { get; set; } = new List<ProductIngredient>();
}
