using Recept.Models;
using System.Globalization;

namespace Recept.Services;


/// <summary>
/// Kontrollerar veckogränser och hanterar varningar vid 80% och 100% 
/// Sparar visade varningar så att de inte visas igen samma vecka.
/// </summary>
public class CategoryLimitChecker : ICategoryLimitChecker
{
    private readonly ICategoryRepository _categories;
    private readonly IRecipeRepository _recipes;
    private readonly IMealPlanRepository _mealPlans;

    public CategoryLimitChecker(
        ICategoryRepository categories,
        IRecipeRepository recipes,
        IMealPlanRepository mealPlans)
    {
        _categories = categories;
        _recipes = recipes;
        _mealPlans = mealPlans;
    }

    public List<string> CheckWarnings(DateOnly date)
    {
        var messages = new List<string>();

        // Hämta veckans datum och ISO-nummer från den gemensamma beräkningen.
        var range = WeekCalculator.GetWeekRange(date);

        int year = range.Year;
        int week = range.Week;

        DateOnly monday = range.Monday;
        DateOnly sunday = range.Sunday;

        // Hämta veckans planerade måltider.
        List<PlannedMeal> plannedMeals = _mealPlans.GetPlannedMeals(monday, sunday);

        // Slår upp varje måltids kategori en gång, istället för en gång per kategori.
        List<int> mealCategoryIds = plannedMeals
            .Select(meal => _recipes.GetRecipe(meal.RecipeId)?.CategoryId ?? -1)
            .ToList();

        // Kontrollera alla kategorier som har en veckogräns.
        foreach (Category category in _categories.GetAll())
        {
            if(category.MaxPerWeek is not int limit)
            {
                continue;
            }

            // Räkna hur många planerade recept som tillhör kategorin.
            int count = mealCategoryIds.Count(id => id == category.Id);

            // 100%: gränsen är nådd.
            if(count >= limit)
            {
                if(!_mealPlans.HasWarning(category.Id, year, week, 100))
                {
                    _mealPlans.AddWarning(new CategoryWarning
                    {
                        CategoryId = category.Id,
                        Year = year,
                        Week = week,
                        Level = 100
                    });
                    messages.Add($"{category.Name} har nått 100 % av gränsen.");
                }
            }

            // 80%: Gränsen är nästan nådd.
            else
            {
                int warningLimit = (int)Math.Ceiling(limit * 0.8m);

                if (count >= warningLimit && !_mealPlans.HasWarning(category.Id, year, week, 80))
                {
                    _mealPlans.AddWarning(new CategoryWarning
                    {
                        CategoryId = category.Id,
                        Year = year,
                        Week = week,
                        Level = 80
                    });
                    messages.Add($"{category.Name} är på 80 % av gränsen.");
                }
            }
        }
        return messages;
    }
}