using TvShowTracker.Api.External;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;
using TvShowTracker.Api.Services.Interfaces;

namespace TvShowTracker.Api.Services
{
    public class TvShowService : ITvShowService
    {
        private readonly ITvShowRepository _repository;
        private readonly EpisodateApiClient _apiClient;

        public TvShowService(ITvShowRepository repository, EpisodateApiClient apiClient)
        {
            _repository = repository;
            _apiClient = apiClient;
        }

        public async Task<IEnumerable<TvShow>> GetAllAsync(int page, int pageSize, string sortBy, string sortOrder) =>
            await _repository.GetAllAsync(page, pageSize, sortBy, sortOrder);

        public async Task<TvShow?> GetByIdAsync(int id) =>
            await _repository.GetByIdAsync(id);

        public async Task<TvShowDetails?> FetchTvShowsDetailsAsync(int id)
        {
            return await _apiClient.FetchTvShowsDetailsAsync(id);
        }
        
        public async Task<IEnumerable<TvShow>> GetByGenreAsync(string genre, int page, int pageSize) =>
           await _repository.GetByGenreAsync(genre, page, pageSize);
    }
}
