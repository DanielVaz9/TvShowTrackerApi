using Microsoft.EntityFrameworkCore;
using TvShowTracker.Api.Data;
using TvShowTracker.Api.Helpers;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;

namespace TvShowTracker.Api.Repositories
{
    public class TvShowRepository : ITvShowRepository
    {
        private readonly AppDbContext _context;

        public TvShowRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<TvShow>> GetAllAsync(int page, int pageSize, string sortBy, string sortOrder)
        {
            var query = _context.TvShows.AsQueryable();
            query = QuerySorter.ApplySorting(query, sortBy, sortOrder);
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        public async Task<TvShow?> GetByIdAsync(int id) =>
        await _context.TvShows.FindAsync(id);

        public async Task<bool> ExistsAsync(int id) =>
            await _context.TvShows.AnyAsync(s => s.Id == id);

        public async Task AddAsync(TvShow show) =>
            await _context.TvShows.AddAsync(show);

        public async Task SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        public async Task<IEnumerable<TvShow>> GetByGenreAsync(string genreName, int page, int pageSize) =>
            await _context.TvShows
                .Include(tv => tv.TvShowGenres)
                .ThenInclude(tg => tg.Genre)
                .Where(tv => tv.TvShowGenres.Any(tg => tg.Genre.Name == genreName))
                .OrderBy(tv => tv.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
    }
}
