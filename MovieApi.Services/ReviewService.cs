using MovieApi.Core.DTOs.Shared;
using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.Entities;
using MovieApi.Core.Exceptions;
using MovieApi.Service.Contracts;

namespace MovieApi.Services
{
    public class ReviewService(IUnitOfWork uow, IMapper mapper) : IReviewService
    {
        public async Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters paging)
        {
            if (!await uow.Movies.AnyAsync(movieId))
                throw new MovieNotFoundException(movieId);

            var (reviews, totalCount) = await uow.Reviews.GetByMovieIdAsync(movieId, paging);
            return PagedResult<ReviewDto>.Create(mapper.Map<IEnumerable<ReviewDto>>(reviews), totalCount, paging);
        }

        public async Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto)
        {
            var movie = await uow.Movies.GetAsync(movieId) ?? throw new MovieNotFoundException(movieId);

            // Regel 1 och 4: max 10 recensioner, eller max 5 om filmen är äldre än 20 år
            var reviewCount = await uow.Reviews.CountByMovieIdAsync(movieId);
            var maxReviews = BusinessRules.MaxReviewsFor(movie.Year);
            if (reviewCount >= maxReviews)
            {
                var reason = BusinessRules.IsOldMovie(movie.Year)
                    ? $"Filmer äldre än {BusinessRules.OldMovieAgeYears} år får max ha {maxReviews} recensioner."
                    : $"En film får max ha {maxReviews} recensioner.";
                throw new BusinessRuleException($"{reason} \"{movie.Title}\" har redan {reviewCount}.");
            }

            var review = mapper.Map<Review>(dto);
            review.MovieId = movieId;
            uow.Reviews.Add(review);
            await uow.CompleteAsync();
            return mapper.Map<ReviewDto>(review);
        }

        public async Task DeleteAsync(int id)
        {
            var review = await uow.Reviews.GetAsync(id) ?? throw new ReviewNotFoundException(id);

            uow.Reviews.Remove(review);
            await uow.CompleteAsync();
        }
    }
}
