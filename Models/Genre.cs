using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TvShowTracker.Api.Models
{
   public class Genre
   {
       [Key]
       [Column("id")]
       public int Id { get; set; }

       [Column("name")]
       public required string Name { get; set; }
   }
}