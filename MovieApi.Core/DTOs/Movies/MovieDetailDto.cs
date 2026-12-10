using MovieApi.Core.DTOs.Reviews;

namespace MovieApi.Core.DTOs.Movies
{
    /// <summary>
    /// En film med detaljer, recensioner och skådespelare.
    /// </summary>
    public record MovieDetailDto
    {
        // Filmdata
        /// <summary>Filmens id.</summary>
        public int Id { get; init; }
        /// <summary>Filmens titel.</summary>
        public string Title { get; init; } = string.Empty;
        /// <summary>Utgivningsår.</summary>
        public int Year { get; init; }
        /// <summary>Längd i minuter.</summary>
        public int Duration { get; init; }
        /// <summary>Regissörens namn.</summary>
        public string Director { get; init; } = string.Empty;
        /// <summary>Filmens genrer.</summary>
        public List<string> Genres { get; init; } = new();
        /// <summary>Produktionsland.</summary>
        public string Country { get; init; } = string.Empty;

        // Från MovieDetails
        /// <summary>Kort handling.</summary>
        public string Synopsis { get; init; } = string.Empty;
        /// <summary>Filmens språk.</summary>
        public string Language { get; init; } = string.Empty;
        /// <summary>Budget i SEK.</summary>
        public decimal Budget { get; init; }

        // Relationer
        /// <summary>Filmens recensioner.</summary>
        public List<ReviewDto> Reviews { get; init; } = new();
        /// <summary>Skådespelarna i filmen och deras roller.</summary>
        public List<MovieActorDto> Actors { get; init; } = new();
    }
}