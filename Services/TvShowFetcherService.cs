using TvShowTracker.Api.Data;
using TvShowTracker.Api.External;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;

namespace TvShowTracker.Api.Services
{
    public class TvShowFetcherService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly EpisodateApiClient _apiClient;

        public TvShowFetcherService(IServiceScopeFactory scopeFactory, EpisodateApiClient apiClient)
        {
            _scopeFactory = scopeFactory;
            _apiClient = apiClient;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();


            while (!await db.Database.CanConnectAsync(stoppingToken))
            {
                Console.WriteLine("Waiting for database...");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                await FetchAndInsertTvShowsAsync();
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task FetchAndInsertTvShowsAsync()
        {
            Console.WriteLine("Starting fetch and insert");

            using var scope = _scopeFactory.CreateScope();
            var tvShowRepository = scope.ServiceProvider.GetRequiredService<ITvShowRepository>();
            var genreRepository = scope.ServiceProvider.GetRequiredService<IGenreRepository>();

            var page = 1;
            var shows = await _apiClient.FetchTvShowsAsync(page);

            while (shows.Any() && page <= 10)
            {
                foreach (var show in shows)
                {
                    var exists = await tvShowRepository.ExistsAsync(show.Id);

                    if (!exists)
                    {
                        var tvShow = new TvShow
                        {
                            Id = show.Id,
                            Name = show.Name,
                            StartDate = show.StartDate,
                            EndDate = show.EndDate,
                            Country = show.Country,
                            Network = show.Network,
                            Status = show.Status,
                            ImageThumbnailPath = show.ImageThumbnailPath,
                        };

                        var showDetails = await _apiClient.FetchTvShowsDetailsAsync(show.Id);
                        
                        if (showDetails != null && showDetails.Genres != null)
                        {
                            foreach (var genreName in showDetails.Genres)
                            {
                                var genre = await genreRepository.GetByNameAsync(genreName);

                                if (genre == null)
                                {
                                    genre = new Genre { Name = genreName };
                                    await genreRepository.AddAsync(genre);
                                    await genreRepository.SaveChangesAsync();
                                }

                                if (!tvShow.TvShowGenres.Any(tg => tg.GenreId == genre.Id))
                                {
                                    tvShow.TvShowGenres.Add(new TvShowGenre
                                    {
                                        TvShow = tvShow,
                                        Genre = genre
                                    });
                                }
                            }
                        }

                        await tvShowRepository.AddAsync(tvShow);
                    }
                }

                await tvShowRepository.SaveChangesAsync();
                page++;
                shows = await _apiClient.FetchTvShowsAsync(page);
            }

            Console.WriteLine("Finished fetch and insert");
        }
    }
}
