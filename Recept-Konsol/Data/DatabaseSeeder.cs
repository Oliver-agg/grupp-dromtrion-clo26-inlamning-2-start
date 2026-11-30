using Recept.Services;
using Recept.Models;

namespace Recept.Data;

public static class DatabaseSeeder
{
    // Fyller en tom databas med en kock och två exempelrecept.
    public static void SeedIfEmpty(IRecipeRepository repository, ICategoryService categories)
    {
        if (repository.GetAllChefs().Count == 0)
        {
            repository.AddChef(new Chef { FirstName = "Kim" });
        }

        if (repository.GetAllRecipes().Count > 0)
        {
            return;
        }

        int chefId = repository.GetAllChefs()[0].Id;

        repository.AddRecipe(new RecipeBuilder()
            .WithName("Pannkakor")
            .WithServings(4)
            .InCategory(GetCategoryId(categories, "Middag"))
            .ByChef(chefId)
            .WithIngredient("vetemjöl", 2.5m, "dl")
            .WithIngredient("mjölk", 6m, "dl")
            .WithIngredient("ägg", 3m, "st")
            .WithIngredient("salt", 0.25m, "tsk")
            .Build());

        repository.AddRecipe(new RecipeBuilder()
            .WithName("Tomatsoppa")
            .WithServings(2)
            .InCategory(GetCategoryId(categories, "Lunch"))
            .ByChef(chefId)
            .WithIngredient("krossade tomater", 400m, "g")
            .WithIngredient("gul lök", 1m, "st")
            .WithIngredient("grönsaksbuljong", 3m, "dl")
            .Build());
    }

        // Slår upp kategorins id på namn, så att seeden inte beror på i vilken ordning kategorierna lades in.
        private static int GetCategoryId(ICategoryService categories, string name) => 
            categories.GetAll().First(c => c.Name == name).Id;
    


    public static void SeedCategoriesIfEmpty(ICategoryRepository repository)
    {
        if (repository.GetAll().Count > 0)
        {
            return;
        }

        foreach(string name in new[] { "Frukost", "Lunch", "Middag", "Efterrätt", "Bakning", "Övrigt"})
        {
            repository.Add(new Category { Name = name });
        }
    }
}