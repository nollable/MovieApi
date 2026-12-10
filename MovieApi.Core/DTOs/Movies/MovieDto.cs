namespace MovieApi.Core.DTOs.Movies
{
    /// <summary>
    /// En film i kort form, används i listor.
    /// </summary>
    public record MovieDto
    {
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
    }
}