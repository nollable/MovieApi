namespace MovieApi.Core.DTOs.Reviews
{
    /// <summary>
    /// En recension av en film.
    /// </summary>
    public record ReviewDto
    {
        /// <summary>Recensionens id.</summary>
        public int Id { get; init; }
        /// <summary>Namnet på den som skrev recensionen.</summary>
        public string ReviewerName { get; init; } = string.Empty;
        /// <summary>Själva recensionen.</summary>
        public string Comment { get; init; } = string.Empty;
        /// <summary>Betyg från 1 till 5, där 5 är bäst.</summary>
        public int Rating { get; init; }
    }
}