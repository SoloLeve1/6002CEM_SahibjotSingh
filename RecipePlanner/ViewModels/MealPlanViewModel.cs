using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.ViewModels;

public partial class MealPlanViewModel : BaseViewModel
{
    private readonly IMealPlanService    _mealPlanService;
    private readonly ILocalRecipeService _localService;
    private readonly IAuthService        _authService;

    public MealPlanViewModel(
        IMealPlanService mealPlanService,
        ILocalRecipeService localService,
        IAuthService authService)
    {
        _mealPlanService = mealPlanService;
        _localService    = localService;
        _authService     = authService;
        Title = "Meal Planner";
        WeekStart = GetMonday(DateTime.Today);
    }

    [ObservableProperty] private DateTime _weekStart;
    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private string   _selectedMealType = "Dinner";

    public ObservableCollection<MealPlan> WeekMeals    { get; } = new();
    public ObservableCollection<Recipe>   MyRecipes    { get; } = new();
    public List<string> MealTypes { get; } = new() { "Breakfast", "Lunch", "Dinner", "Snack" };

    [RelayCommand]
    private async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var uid = _authService.CurrentUser?.Uid ?? string.Empty;

            WeekMeals.Clear();
            var plans = await _mealPlanService.GetMealPlansAsync(uid, WeekStart);
            foreach (var p in plans.OrderBy(p => p.PlannedDate))
                WeekMeals.Add(p);

            MyRecipes.Clear();
            var recipes = await _localService.GetAllRecipesAsync(uid);
            foreach (var r in recipes)
                MyRecipes.Add(r);
        });
    }

    [RelayCommand]
    private async Task AddMealPlanAsync(Recipe recipe)
    {
        var uid = _authService.CurrentUser?.Uid ?? string.Empty;
        var plan = new MealPlan
        {
            RecipeId       = recipe.Id,
            RecipeTitle    = recipe.Title,
            RecipeImageUrl = recipe.ImageUrl,
            PlannedDate    = SelectedDate,
            MealType       = SelectedMealType,
            UserId         = uid,
        };
        await _mealPlanService.SaveMealPlanAsync(plan);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteMealPlanAsync(MealPlan plan)
    {
        await _mealPlanService.DeleteMealPlanAsync(plan);
        WeekMeals.Remove(plan);
    }

    [RelayCommand]
    private void PreviousWeek()
    {
        WeekStart = WeekStart.AddDays(-7);
        LoadCommand.Execute(null);
    }

    [RelayCommand]
    private void NextWeek()
    {
        WeekStart = WeekStart.AddDays(7);
        LoadCommand.Execute(null);
    }

    private static DateTime GetMonday(DateTime date) =>
        date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
}
