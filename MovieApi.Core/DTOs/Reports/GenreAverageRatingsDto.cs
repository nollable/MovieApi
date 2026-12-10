namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// Snittbetyget för en genre.
    /// </summary>
    public record GenreAverageRatingsDto
    {
        /// <summary>Genrens namn.</summary>
        public string Genre { get; init; } = null!;
        /// <summary>Snittbetyg från 1 till 5. Blir 0 om genren saknar recensioner.</summary>
        public double AverageRating { get; init; }
        /// <summary>Antal recensioner som snittet bygger på.</summary>
        public int ReviewCount { get; init; }
    }
}
