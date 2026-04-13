# 🍽️ Recipe Planner – 6002CEM Mobile App Development

A cross-platform mobile app built with **.NET MAUI** and **C#**.

## Quick Start – No API Keys Needed

This app works completely out of the box:
- **Authentication** – stored locally in SQLite (register any email + password)
- **Recipe Search** – uses [TheMealDB](https://www.themealdb.com) free public API (no key required)
- **Data** – SQLite local database

## How to Run

### Prerequisites
- **Windows:** Visual Studio 2022 with the **.NET MAUI** workload installed  
  *(Installer → Workloads → .NET Multi-platform App UI development)*
- An Android emulator or physical Android device (API 21+)  
  *or* Windows machine target (runs as a desktop app instantly)

### Steps
1. Unzip `RecipePlanner.zip`
2. Open `RecipePlanner.sln` in Visual Studio 2022
3. Wait for NuGet packages to restore (status bar at bottom)
4. Select **Android Emulator** or **Windows Machine** from the run dropdown
5. Press **F5** – the app launches on the Login screen
6. Tap **Register** → create any account (e.g. test@test.com / password123)
7. You're in! Use the ☰ menu to navigate

## Features

| Screen | What it does |
|---|---|
| Login / Register | Local account with hashed passwords |
| Home | Welcome banner, category chips, featured recipes from TheMealDB API |
| Search | Search TheMealDB by name or category |
| Recipe Detail | Full details, save locally, add to meal plan, favourite |
| My Recipes | Full CRUD – add, edit, delete your own recipes |
| Meal Planner | Plan meals by day & meal type for the week |
| Favourites | Heart any recipe to save it here |
| Profile | Stats + logout |

## Architecture – MVVM

```
RecipePlanner/
├── Models/         Recipe, MealPlan, Favourite, UserProfile
├── ViewModels/     BaseViewModel + 10 ViewModels (zero code-behind)
├── Views/          10 XAML pages
├── Services/       Auth (local SQLite), MealDbApiService
├── Interfaces/     IAuthService, IRecipeApiService, ILocalRecipeService, ...
├── Database/       RecipeDatabase (SQLite singleton)
├── Controls/       RecipeCard (custom control)
├── Converters/     StringNotEmpty, Initials, InvertBool
└── Helpers/        AppConstants
```

**Design patterns:** MVVM, Singleton, Repository, Strategy, Dependency Injection, Template Method

## Cloud / API Integration

**TheMealDB** (https://www.themealdb.com/api/json/v1/1) – completely free, no registration:
- `/search.php?s={name}` – search recipes
- `/lookup.php?i={id}` – full recipe detail  
- `/filter.php?c={category}` – filter by category
- `/categories.php` – list all categories

## Module Info

| | |
|---|---|
| Module | 6002CEM – Mobile App Development |
| Cohort | Jan–May 2025/26 |
| Framework | .NET MAUI (C#) |
| Assessment | CW2 – 75% of module mark |
