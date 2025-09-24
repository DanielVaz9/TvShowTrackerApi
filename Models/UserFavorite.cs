using System.ComponentModel.DataAnnotations.Schema;

namespace TvShowTracker.Api.Models
{
    public class UserFavorite
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("tv_show_id")]
        public int TvShowId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("user_id")]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("TvShowId")]
        public required TvShow TvShow { get; set; }

    }
}
