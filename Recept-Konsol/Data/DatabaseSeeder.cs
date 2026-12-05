using Recept.Services;
using Recept.Models;

namespace Recept.Data;

public static class DatabaseSeeder
{
    // Fyller en tom databas med en kock och två exempelrecept.
    // Det görs bara vid första start, när det varken finns kockar eller recept.
    // Har användaren själv tagit bort alla recept ska de inte komma tillbaka.
    public static void SeedIfEmpty(IRecipeRepository repository, ICategoryService categories)
    {
        bool isFirstStart = repository.GetAllChefs().Count == 0 && repository.GetAllRecipes().Count == 0;
        if (!isFirstStart)
        {
            return;
        }

        repository.AddChef(new Chef { FirstName = "Kim" });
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

    // Slår upp kategorins id på namn. Finns den inte hamnar receptet i "Övrigt",
    // som aldrig kan tas bort, så att seeden inte kan krascha programmet.
    private static int GetCategoryId(ICategoryService categories, string name)
    {
        List<Category> all = categories.GetAll();
        Category category = all.FirstOrDefault(c => c.Name == name)
            ?? all.First(c => c.Name == "Övrigt");
        return category.Id;
    }

    public static void SeedCategoriesIfEmpty(ICategoryRepository repository)
    {
        if (repository.GetAll().Count > 0)
        {
            return;
        }

        foreach (string name in new[] { "Frukost", "Lunch", "Middag", "Efterrätt", "Bakning", "Övrigt" })
        {
            repository.Add(new Category { Name = name });
        }
    }
}