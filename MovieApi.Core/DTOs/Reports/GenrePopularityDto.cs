using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// En genre och hur många filmer den har.
    /// </summary>
    public record GenrePopularityDto
    {
        /// <summary>Genrens namn.</summary>
        public string Genre { get; init; } = null!;
        /// <summary>Antal filmer i genren.</summary>
        public int MovieCount { get; init; }
    }
}
