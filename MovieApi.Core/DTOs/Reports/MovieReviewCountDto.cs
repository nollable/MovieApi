namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// En film och hur många recensioner den har.
    /// </summary>
    public record MovieReviewCountDto
    {
        /// <summary>Filmens id.</summary>
        public int Id { get; init; }
        /// <summary>Filmens titel.</summary>
        public string Title { get; init; } = null!;
        /// <summary>Antal recensioner.</summary>
        public int ReviewCount { get; init; }
    }
}
