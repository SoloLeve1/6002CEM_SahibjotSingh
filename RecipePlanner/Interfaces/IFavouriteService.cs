using RecipePlanner.Models;

namespace RecipePlanner.Interfaces;

/// <summary>
/// Contract for favourites CRUD operations.
/// </summary>
public interface IFavouriteService
{
    Task<List<Favourite>> GetFavouritesAsync(string userId);
    Task<bool> IsFavouriteAsync(int recipeId, string userId);
    Task<int> AddFavouriteAsync(Favourite favourite);
    Task<int> RemoveFavouriteAsync(int recipeId, string userId);
}
