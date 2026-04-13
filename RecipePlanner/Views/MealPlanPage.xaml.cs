using RecipePlanner.Models;
using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class MealPlanPage : ContentPage
{
    private readonly MealPlanViewModel _vm;

    public MealPlanPage(MealPlanViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }

    private void OnAddToMealPlan(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Recipe recipe)
            _vm.AddMealPlanCommand.Execute(recipe);
    }

    private void OnDeleteMealPlan(object sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.BindingContext is MealPlan plan)
            _vm.DeleteMealPlanCommand.Execute(plan);
    }
}
