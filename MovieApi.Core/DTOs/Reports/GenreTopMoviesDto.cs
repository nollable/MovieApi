namespace MovieApi.Core.DTOs.Reports
{
    /// <summary>
    /// De bästa filmerna i en genre.
    /// </summary>
    public record GenreTopMoviesDto
    {
        /// <summary>Genrens namn.</summary>
        public string Genre { get; init; } = null!;
        /// <summary>Upp till fem filmer, högst snittbetyg först.</summary>
        public List<MovieRatingDto> TopMovies { get; init; } = new();
    }
}
