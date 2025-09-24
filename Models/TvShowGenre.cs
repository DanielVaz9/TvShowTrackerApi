using System.ComponentModel.DataAnnotations.Schema;

namespace TvShowTracker.Api.Models
{
    public class TvShowGenre
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("tv_show_id")]
        public int TvShowId { get; set; }

        [Column("genre_id")]
        public int GenreId { get; set; }

        [ForeignKey("TvShowId")]
        public TvShow TvShow { get; set; } = null!;

        [ForeignKey("GenreId")]
        public Genre Genre { get; set; } = null!;
    }
}