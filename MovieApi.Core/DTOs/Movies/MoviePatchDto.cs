using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Movies
{
    // Platt: fält från både Movie och MovieDetails i samma objekt,
    // så att båda kan patchas i ett anrop.
    // class med set (inte record med init), eftersom patchen ändrar fälten i efterhand.
    public class MoviePatchDto
    {
        // Från Movie
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, 800)]
        public int Duration { get; set; }

        // Från MovieDetails
        [Required]
        public string Synopsis { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }
    }
}