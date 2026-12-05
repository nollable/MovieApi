using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;

namespace MovieApi.Services
{
    public class ReviewService(IUnitOfWork uow, IMapper mapper) : IReviewService
    {
        public async Task<IEnumerable<ReviewDto>> GetReviewsAsync(int movieId) =>
            mapper.Map<IEnumerable<ReviewDto>>(await uow.Reviews.GetByMovieIdAsync(movieId));

        public async Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto)
        {
            var review = mapper.Map<Review>(dto);
            review.MovieId = movieId;
            uow.Reviews.Add(review);
            await uow.CompleteAsync();
            return mapper.Map<ReviewDto>(review);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await uow.Reviews.GetAsync(id);
            if (review is null) return false;

            uow.Reviews.Remove(review);
            await uow.CompleteAsync();
            return true;
        }
    }
}
