using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Services.Interfaces
{
   public interface IGenreService
   {
       Task<Genre> GetOrCreateGenreAsync(string name);
       Task LinkTvShowToGenreAsync(TvShow tvShow, Genre genre);
   }
}