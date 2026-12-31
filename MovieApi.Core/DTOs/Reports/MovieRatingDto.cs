namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// En film och dess snittbetyg.
    /// </summary>
    public record MovieRatingDto
    {
        /// <summary>Filmens id.</summary>
        public int Id { get; init; }
        /// <summary>Filmens titel.</summary>
        public string Title { get; init; } = null!;
        /// <summary>Snittbetyg från 1 till 5. Blir 0 om filmen saknar recensioner.</summary>
        public double AverageRating { get; init; }
    }
}
