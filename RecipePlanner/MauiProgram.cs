using Microsoft.Extensions.Logging;
using RecipePlanner.Database;
using RecipePlanner.Interfaces;
using RecipePlanner.Services;
using RecipePlanner.ViewModels;
using RecipePlanner.Views;

namespace RecipePlanner;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
               .ConfigureFonts(fonts => { });

        // Database
        builder.Services.AddSingleton<RecipeDatabase>();

        // Services
        builder.Services.AddSingleton<IAuthService,        FirebaseAuthService>();
        builder.Services.AddSingleton<IRecipeApiService,   MealDbApiService>();
        builder.Services.AddSingleton<ILocalRecipeService, LocalRecipeService>();
        builder.Services.AddSingleton<IMealPlanService,    MealPlanService>();
        builder.Services.AddSingleton<IFavouriteService,   FavouriteService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<RecipeDetailViewModel>();
        builder.Services.AddTransient<MyRecipesViewModel>();
        builder.Services.AddTransient<AddEditRecipeViewModel>();
        builder.Services.AddTransient<MealPlanViewModel>();
        builder.Services.AddTransient<FavouritesViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        // Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<RecipeDetailPage>();
        builder.Services.AddTransient<MyRecipesPage>();
        builder.Services.AddTransient<AddEditRecipePage>();
        builder.Services.AddTransient<MealPlanPage>();
        builder.Services.AddTransient<FavouritesPage>();
        builder.Services.AddTransient<ProfilePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
