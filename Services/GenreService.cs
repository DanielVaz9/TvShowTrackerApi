using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;
using TvShowTracker.Api.Services.Interfaces;

namespace TvShowTracker.Api.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _repository;

        public GenreService(IGenreRepository repository)
        {
            _repository = repository;
        }

        public async Task<Genre> GetOrCreateGenreAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Genre name cannot be empty.", nameof(name));

            var genre = await _repository.GetByNameAsync(name);
            if (genre != null)
                return genre;

            genre = new Genre { Name = name };
            await _repository.AddAsync(genre);
            await _repository.SaveChangesAsync();

            return genre;
        }

        public Task LinkTvShowToGenreAsync(TvShow tvShow, Genre genre)
        {
            if (tvShow == null)
                throw new ArgumentNullException(nameof(tvShow));
            if (genre == null)
                throw new ArgumentNullException(nameof(genre));

            if (!tvShow.TvShowGenres.Any(tg => tg.GenreId == genre.Id))
            {
                tvShow.TvShowGenres.Add(new TvShowGenre
                {
                    TvShow = tvShow,
                    Genre = genre
                });
            }

            return Task.CompletedTask;
        }
    }
}
