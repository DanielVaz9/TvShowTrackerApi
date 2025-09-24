using Microsoft.EntityFrameworkCore;
using TvShowTracker.Api.Data;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Repositories.Interfaces;

namespace TvShowTracker.Api.Repositories
{
   public class GenreRepository : IGenreRepository
   {
       private readonly AppDbContext _context;

       public GenreRepository(AppDbContext context)
       {
           _context = context;
       }

       public async Task<Genre?> GetByNameAsync(string name) =>
           await _context.Set<Genre>().FirstOrDefaultAsync(g => g.Name == name);

       public async Task AddAsync(Genre genre) =>
           await _context.Set<Genre>().AddAsync(genre);

       public async Task SaveChangesAsync() =>
           await _context.SaveChangesAsync();
   }
}