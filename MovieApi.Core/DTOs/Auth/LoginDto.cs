using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Auth
{
    /// <summary>
    /// Det som skickas in för att logga in.
    /// </summary>
    public record LoginDto
    {
        /// <summary>E-postadressen kontot skapades med.</summary>
        [Required]
        [EmailAddress]
        public string Email { get; init; } = string.Empty;

        /// <summary>Lösenord.</summary>
        [Required]
        public string Password { get; init; } = string.Empty;
    }
}