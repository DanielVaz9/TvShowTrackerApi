using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;
using TvShowTracker.Api.Services.Interfaces;

namespace TvShowTracker.Api.Services
{
    public class UserFavoriteService : IUserFavoriteService
    {
        private readonly IUserFavoriteRepository _favoriteRepository;
        private readonly ITvShowRepository _tvShowRepository;

        public UserFavoriteService(IUserFavoriteRepository favoriteRepository, ITvShowRepository tvShowRepository)
        {
            _favoriteRepository = favoriteRepository;
            _tvShowRepository = tvShowRepository;
        }

        public async Task<bool> AddFavoriteAsync(string userId, int tvShowId)
        {
            var existing = await _favoriteRepository.GetAsync(userId, tvShowId);
            if (existing != null) return false;

            var tvShow = await _tvShowRepository.GetByIdAsync(tvShowId);
            if (tvShow == null) throw new KeyNotFoundException("TV show not found.");

            var favorite = new UserFavorite
            {
                TvShowId = tvShowId,
                TvShow = tvShow,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            await _favoriteRepository.AddAsync(favorite);
            return true;
        }

        public async Task RemoveFavoriteAsync(string userId, int tvShowId)
        {
            await _favoriteRepository.RemoveAsync(userId, tvShowId);
        }

        public async Task<UserFavorite?> GetFavoriteAsync(string userId, int tvShowId)
        {
            return await _favoriteRepository.GetAsync(userId, tvShowId);
        }

        public async Task<List<TvShow>> GetFavoritesAsync(string userId)
        {
            return await _favoriteRepository.GetFavoritesAsync(userId);
        }
    }
}
