using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Actors
{
    /// <summary>
    /// Det som skickas in för att uppdatera en skådespelare.
    /// </summary>
    public record ActorUpdateDto
    {
        /// <summary>Skådespelarens namn.</summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; init; } = string.Empty;

        /// <summary>Födelseår.</summary>
        [Range(1850, 2026)]
        public int BirthYear { get; init; }
    }
}