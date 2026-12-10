namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// En skådespelare och hur många filmer hen är med i.
    /// </summary>
    public record ActorMovieCountDto
    {
        /// <summary>Skådespelarens id.</summary>
        public int Id { get; init; }
        /// <summary>Skådespelarens namn.</summary>
        public string Name { get; init; } = null!;
        /// <summary>Antal filmer.</summary>
        public int MovieCount { get; init; }
    }
}
