using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Movies
{
    // Platt: fält från både Movie och MovieDetails i samma objekt,
    // så att båda kan patchas i ett anrop.
    // class med set (inte record med init), eftersom patchen ändrar fälten i efterhand.
    /// <summary>
    /// Fälten som kan ändras med JSON Patch. Fältnamnet används som path, t.ex. /budget.
    /// </summary>
    public class MoviePatchDto
    {
        // Från Movie
        /// <summary>Filmens titel. Måste vara unik.</summary>
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Utgivningsår.</summary>
        [Range(1888, 2100)]
        public int Year { get; set; }

        /// <summary>Längd i minuter.</summary>
        [Range(1, 800)]
        public int Duration { get; set; }

        // Från MovieDetails
        /// <summary>Kort handling.</summary>
        [Required]
        public string Synopsis { get; set; } = string.Empty;

        /// <summary>Filmens språk, t.ex. English.</summary>
        [Required]
        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        /// <summary>Budget i SEK. En dokumentär får max ha 1 000 000.</summary>
        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }
    }
}