using RecipePlanner.Models;

namespace RecipePlanner.Interfaces;

/// <summary>
/// Contract for meal plan CRUD operations.
/// </summary>
public interface IMealPlanService
{
    Task<List<MealPlan>> GetMealPlansAsync(string userId, DateTime weekStart);
    Task<int> SaveMealPlanAsync(MealPlan plan);
    Task<int> DeleteMealPlanAsync(MealPlan plan);
    Task<List<MealPlan>> GetAllMealPlansAsync(string userId);
}
