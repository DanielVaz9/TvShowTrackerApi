using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Services.Interfaces
{
    public interface IUserFavoriteService
    {
        Task<bool> AddFavoriteAsync(string userId, int tvShowId);
        Task RemoveFavoriteAsync(string userId, int tvShowId);
        Task<UserFavorite?> GetFavoriteAsync(string userId, int tvShowId);
        Task<List<TvShow>> GetFavoritesAsync(string userId);
    }
}