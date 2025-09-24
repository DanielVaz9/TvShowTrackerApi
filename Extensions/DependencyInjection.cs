using Microsoft.Extensions.DependencyInjection;
using TvShowTracker.Api.Data;
using TvShowTracker.Api.Services;
using TvShowTracker.Api.Services.Interfaces;
using TvShowTracker.Api.Repositories;
using TvShowTracker.Api.Repositories.Interfaces;
using TvShowTracker.Api.External;

namespace TvShowTracker.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddHttpClient<EpisodateApiClient>();

            services.AddScoped<ITvShowService, TvShowService>();
            services.AddScoped<ITvShowRepository, TvShowRepository>();

            services.AddScoped<IUserFavoriteRepository, UserFavoriteRepository>();
            services.AddScoped<IUserFavoriteService, UserFavoriteService>();

            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IGenreRepository, GenreRepository>();

            services.AddHostedService<TvShowFetcherService>();
            return services;
        }
    }
}
