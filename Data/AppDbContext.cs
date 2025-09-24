using Microsoft.EntityFrameworkCore;
using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TvShow> TvShows { get; set; }
        public DbSet<UserFavorite> UserFavorites { get; set; }
        //public DbSet<Genre> Genres { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //
        //    modelBuilder.Entity<TvShowGenre>()
        //        .HasKey(tg => new { tg.TvShowId, tg.GenreId });
        //
        //    modelBuilder.Entity<TvShowGenre>()
        //        .HasOne(tg => tg.TvShow)
        //        .WithMany(t => t.TvShowGenres)
        //        .HasForeignKey(tg => tg.TvShowId);
        //
        //    modelBuilder.Entity<TvShowGenre>()
        //        .HasOne(tg => tg.Genre)
        //        .WithMany(g => g.TvShowGenres)
        //        .HasForeignKey(tg => tg.GenreId);
        //}

    }
}
