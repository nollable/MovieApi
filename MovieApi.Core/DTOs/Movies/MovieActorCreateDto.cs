using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Movies
{
    /// <summary>
    /// Det som skickas in för att lägga till en skådespelare i en film.
    /// </summary>
    public record MovieActorCreateDto
    {
        /// <summary>Id för skådespelaren. Måste finnas och får inte redan vara med i filmen.</summary>
        [Range(1, int.MaxValue)]
        public int ActorId { get; init; }

        /// <summary>Rollen i filmen, t.ex. Main antagonist.</summary>
        [Required]
        [MaxLength(100)]
        public string Role { get; init; } = string.Empty;
    }
}