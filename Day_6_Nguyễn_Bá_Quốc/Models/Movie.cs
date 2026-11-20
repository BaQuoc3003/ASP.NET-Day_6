using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Day_6_Nguyễn_Bá_Quốc.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string? Title { get; set; }
        [Required]
        public string? ReleaseDate { get; set; }
        [Required]
        public string? Duration { get; set; }

        public int GenreId { get; set; }

        public Genre? Genre { get; set; }
    }
}
