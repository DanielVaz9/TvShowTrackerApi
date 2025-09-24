using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Repositories.Interfaces
{
    public interface IUserFavoriteRepository
    {
        Task AddAsync(UserFavorite favorite);
        Task RemoveAsync(string userId, int tvShowId);
        Task<UserFavorite?> GetAsync(string userId, int tvShowId);
        Task<List<TvShow>> GetFavoritesAsync(string userId);
    }
}
