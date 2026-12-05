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
            if (!await uow.Movies.AnyAsync(movieId))
                throw new MovieNotFoundException(movieId);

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
