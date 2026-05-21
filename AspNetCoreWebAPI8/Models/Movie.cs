using System.ComponentModel.DataAnnotations;

namespace AspNetCoreWebAPI8.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string? Title { get; set; }

        [Required]
        [StringLength(50)]
        public string? Genre { get; set; }

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Range(0, 500)]
        public decimal? Price { get; set; }
    }
}
