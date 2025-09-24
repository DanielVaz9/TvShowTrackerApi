using System.Net.Http.Json;

namespace TvShowTracker.Api.External
{
    public class EpisodateApiClient
    {
        private readonly HttpClient _httpClient;

        public EpisodateApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<TvShowDto>> FetchTvShowsAsync(int page)
        {
            var response = await _httpClient.GetAsync($"https://www.episodate.com/api/most-popular?page={page}");

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                Console.WriteLine("Rate limited. Waiting 10 seconds before retry...");
                await Task.Delay(TimeSpan.FromSeconds(10));
                return await FetchTvShowsAsync(page);
            }

            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<TvShowApiResponse>();
            return data?.TvShows ?? new List<TvShowDto>();
        }

        public async Task<TvShowDetails?> FetchTvShowsDetailsAsync(int id)
        {
            var response = await _httpClient.GetAsync($"https://www.episodate.com/api/show-details?q={id}");

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                Console.WriteLine("Rate limited. Waiting 10 seconds before retry...");
                await Task.Delay(TimeSpan.FromSeconds(10));
                return await FetchTvShowsDetailsAsync(id);
            }

            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<TvShowDetailsDto>();
            return data?.TvShowDetails;
        }
    }
}
