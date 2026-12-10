namespace MovieApi.Core.DTOs.Movies
{
    /// <summary>
    /// En skådespelare i en film, med sin roll.
    /// </summary>
    public record MovieActorDto
    {
        /// <summary>Skådespelarens id.</summary>
        public int ActorId { get; init; }
        /// <summary>Skådespelarens namn.</summary>
        public string Name { get; init; } = string.Empty;
        /// <summary>Födelseår.</summary>
        public int BirthYear { get; init; }
        /// <summary>Rollen i filmen.</summary>
        public string Role { get; init; } = string.Empty;
    }
}