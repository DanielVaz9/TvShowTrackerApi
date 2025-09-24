using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Repositories.Interfaces
{
   public interface IGenreRepository
   {
       Task<Genre?> GetByNameAsync(string name);
       Task AddAsync(Genre genre);
       Task SaveChangesAsync();
   }
}