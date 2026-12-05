using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reports;

namespace MovieApi.Data.Repositories
{
    public class ReportRepository(MovieContext context) : IReportRepository
    {
        public async Task<IEnumerable<GenrePopularityDto>> GetPopularGenresAsync() =>
            await context.Genres
                .Select(g => new GenrePopularityDto { Genre = g.Name, MovieCount = g.Movies.Count() })
                .OrderByDescending(g => g.MovieCount)
                .ToListAsync();

        public async Task<MovieReviewCountDto?> GetMovieWithMostReviewsAsync() =>
            await context.Movies
                .Select(m => new MovieReviewCountDto { Id = m.Id, Title = m.Title, ReviewCount = m.Reviews.Count() })
                .OrderByDescending(m => m.ReviewCount)
                .FirstOrDefaultAsync();

        public async Task<IEnumerable<MovieDurationDto>> GetLongestMoviesPerCountryAsync() =>
            await context.Countries
                .Where(c => c.Movies.Any())
                .Select(c => c.Movies
                    .OrderByDescending(m => m.Duration)
                    .Select(m => new MovieDurationDto { Id = m.Id, Title = m.Title, Duration = m.Duration, Country = c.Name })
                    .First())
                .OrderByDescending(x => x.Duration)
                .ToListAsync();

        public async Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync() =>
            await context.Actors
                .Select(a => new ActorMovieCountDto { Id = a.Id, Name = a.Name, MovieCount = a.MovieActors.Count() })
                .OrderByDescending(a => a.MovieCount)
                .Take(5)
                .ToListAsync();

        public async Task<IEnumerable<GenreAverageRatingsDto>> GetAverageRatingPerGenreAsync() =>
            await context.Genres
                .Select(g => new GenreAverageRatingsDto
                {
                    Genre = g.Name,
                    ReviewCount = g.Movies.SelectMany(m => m.Reviews).Count(),
                    AverageRating = g.Movies.SelectMany(m => m.Reviews).Average(r => (double?)r.Rating) ?? 0
                })
                .OrderByDescending(r => r.AverageRating)
                .ToListAsync();

        public async Task<IEnumerable<GenreTopMoviesDto>> GetTop5PerGenreAsync() =>
            await context.Genres
                .Select(g => new GenreTopMoviesDto
                {
                    Genre = g.Name,
                    TopMovies = g.Movies
                        .Select(m => new MovieRatingDto
                        {
                            Id = m.Id,
                            Title = m.Title,
                            AverageRating = m.Reviews.Average(r => (double?)r.Rating) ?? 0
                        })
                        .OrderByDescending(x => x.AverageRating)
                        .Take(5)
                        .ToList()
                })
                .ToListAsync();
    }
}
