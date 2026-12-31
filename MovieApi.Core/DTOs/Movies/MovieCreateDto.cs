using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Movies
{
    /// <summary>
    /// Det som skickas in för att skapa en ny film.
    /// </summary>
    public record MovieCreateDto
    {
        /// <summary>Filmens titel. Måste vara unik.</summary>
        [Required]
        [MaxLength(100)]
        public string Title { get; init; } = string.Empty;

        /// <summary>Utgivningsår.</summary>
        [Range(1888, 2100)]
        public int Year { get; init; }

        /// <summary>Längd i minuter.</summary>
        [Range(1, 800)]
        public int Duration { get; init; }

        /// <summary>Id för filmens genrer. Minst en.</summary>
        [MinLength(1, ErrorMessage = "En film måste ha minst en genre.")]
        public List<int> GenreIds { get; init; } = new();

        /// <summary>Id för regissören. Måste finnas.</summary>
        [Range(1, int.MaxValue)]
        public int DirectorId { get; init; }

        /// <summary>Id för produktionslandet. Måste finnas.</summary>
        [Range(1, int.MaxValue)]
        public int CountryId { get; init; }

        // MovieDetails skapas samtidigt som filmen

        /// <summary>Kort handling.</summary>
        [Required]
        public string Synopsis { get; init; } = string.Empty;

        /// <summary>Filmens språk, t.ex. English.</summary>
        [Required]
        [MaxLength(50)]
        public string Language { get; init; } = string.Empty;

        /// <summary>Budget i SEK. En dokumentär får max ha 1 000 000.</summary>
        [Range(0, double.MaxValue)]
        public decimal Budget { get; init; }
    }
}