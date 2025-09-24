using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Repositories.Interfaces
{
    public interface ITvShowRepository
    {
        Task<IEnumerable<TvShow>> GetAllAsync(int page, int pageSize, string sortBy, string sortOrder);
        Task<TvShow?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task AddAsync(TvShow show);
        Task SaveChangesAsync();

         Task<IEnumerable<TvShow>> GetByGenreAsync(string genreName, int page, int pageSize);
    }
}
