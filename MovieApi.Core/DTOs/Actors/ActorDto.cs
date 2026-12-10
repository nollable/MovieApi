namespace MovieApi.Core.DTOs.Actors
{
    /// <summary>
    /// En skådespelare.
    /// </summary>
    public record ActorDto
    {
        /// <summary>Skådespelarens id.</summary>
        public int Id { get; init; }
        /// <summary>Skådespelarens namn.</summary>
        public string Name { get; init; } = string.Empty;
        /// <summary>Födelseår.</summary>
        public int BirthYear { get; init; }
    }
}
