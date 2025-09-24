using System.ComponentModel.DataAnnotations.Schema;

namespace TvShowTracker.Api.Models
{
    public class TvShow
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("end_date")]
        public DateTime? EndDate { get; set; }

        [Column("country")]
        public string? Country { get; set; } = string.Empty;

        [Column("network")]
        public string? Network { get; set; } = string.Empty;

        [Column("status")]
        public string? Status { get; set; } = string.Empty;

        [Column("thumbnail_path")]
        public string? ImageThumbnailPath { get; set; } = string.Empty;

       public ICollection<TvShowGenre> TvShowGenres { get; set; } = new List<TvShowGenre>();
    }
}