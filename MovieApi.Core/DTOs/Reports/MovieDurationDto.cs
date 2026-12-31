namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// Den längsta filmen från ett land.
    /// </summary>
    public record MovieDurationDto
    {
        /// <summary>Filmens id.</summary>
        public int Id { get; init; }
        /// <summary>Filmens titel.</summary>
        public string Title { get; init; } = null!;
        /// <summary>Längd i minuter.</summary>
        public int Duration { get; init; }
        /// <summary>Landet.</summary>
        public string Country { get; init; } = null!;
    }
}
