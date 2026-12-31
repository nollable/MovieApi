using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs.Auth
{
    /// <summary>
    /// Det som skickas in för att skapa ett nytt konto.
    /// </summary>
    public record RegisterDto
    {
        /// <summary>E-postadress. Används också som användarnamn.</summary>
        [Required]
        [EmailAddress]
        public string Email { get; init; } = string.Empty;

        /// <summary>Lösenord. Minst 8 tecken med stor och liten bokstav, siffra och specialtecken.</summary>
        [Required]
        [MinLength(8)]
        public string Password { get; init; } = string.Empty;

        /// <summary>Fullständigt namn. Valfritt.</summary>
        [MaxLength(100)]
        public string? FullName { get; init; }
    }
}