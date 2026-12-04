namespace Recept.Models;

/// <summary>
/// Ett recept. Minimal modell: bara det som README:n kräver.
/// </summary>
public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Servings { get; set; }
    public List<Ingredient> Ingredients { get; set; } = new();

    public int CategoryId { get; set; } //Koppling till kategori

    public int? ChefId { get; set; } //Vilken kock som skapade receptet

    public string Note { get; set; } = ""; //Valfri anteckning

}
