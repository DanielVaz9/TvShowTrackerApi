using Microsoft.EntityFrameworkCore;
using TvShowTracker.Api.Data;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;

namespace TvShowTracker.Api.Repositories
{
    public class UserFavoriteRepository : IUserFavoriteRepository
    {
        private readonly AppDbContext _context;

        public UserFavoriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserFavorite favorite)
        {
            _context.UserFavorites.Add(favorite);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int tvShowId)
        {
            var favorite = await _context.UserFavorites
                .FirstOrDefaultAsync(f => f.TvShowId == tvShowId && f.UserId == userId);

            if (favorite != null)
            {
                _context.UserFavorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<UserFavorite?> GetAsync(string userId, int tvShowId)
        {
            return await _context.UserFavorites
                .Include(f => f.TvShow)
                .FirstOrDefaultAsync(f => f.TvShowId == tvShowId && f.UserId == userId);
        }

        public async Task<List<TvShow>> GetFavoritesAsync(string userId)
        {
            return await _context.UserFavorites
                .Where(f => f.UserId == userId)
                .Include(f => f.TvShow)
                .Select(f => f.TvShow)
                .ToListAsync();
        }
    }
}