using MovieApi.Core.DTOs.Reports;

namespace MovieApi.Core.DomainContracts
{
    public interface IReportRepository
    {
        Task<IEnumerable<GenrePopularityDto>> GetPopularGenresAsync();
        Task<MovieReviewCountDto?> GetMovieWithMostReviewsAsync();
        Task<IEnumerable<MovieDurationDto>> GetLongestMoviesPerCountryAsync();
        Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync();
        Task<IEnumerable<GenreAverageRatingsDto>> GetAverageRatingPerGenreAsync();
        Task<IEnumerable<GenreTopMoviesDto>> GetTop5PerGenreAsync();
    }
}

