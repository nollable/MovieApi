using MovieApi.Core.DTOs.Reports;

namespace MovieApi.Service.Contracts
{
    public interface IReportService
    {
        Task<IEnumerable<GenrePopularityDto>> GetPopularGenresAsync();
        Task<MovieReviewCountDto> GetMovieWithMostReviewsAsync(); // 404 om det inte finns några recensioner
        Task<IEnumerable<MovieDurationDto>> GetLongestMoviesPerCountryAsync();
        Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync();
        Task<IEnumerable<GenreAverageRatingsDto>> GetAverageRatingPerGenreAsync();
        Task<IEnumerable<GenreTopMoviesDto>> GetTop5PerGenreAsync();
    }
}
