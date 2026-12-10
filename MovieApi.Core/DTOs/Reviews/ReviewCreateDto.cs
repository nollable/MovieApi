using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Reviews
{
    /// <summary>
    /// Det som skickas in för att skapa en recension.
    /// </summary>
    public record ReviewCreateDto
    {
        /// <summary>Namnet på den som skriver recensionen.</summary>
        [Required]
        [MaxLength(100)]
        public string ReviewerName { get; init; } = string.Empty;

        /// <summary>Själva recensionen.</summary>
        [Required]
        [MaxLength(1000)]
        public string Comment { get; init; } = string.Empty;

        /// <summary>Betyg, där 5 är bäst.</summary>
        [Range(1, 5)]
        public int Rating { get; init; }
    }
}