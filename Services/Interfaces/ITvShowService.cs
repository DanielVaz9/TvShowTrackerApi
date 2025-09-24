using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Services.Interfaces
{
    public interface ITvShowService
    {
        Task<IEnumerable<TvShow>> GetAllAsync(int page, int pageSize, string sortBy, string sortOrder);
        Task<TvShow?> GetByIdAsync(int id);
        Task<TvShowDetails?> FetchTvShowsDetailsAsync(int id);
        Task<IEnumerable<TvShow>> GetByGenreAsync(string genre, int page, int pageSize);
    }
}
