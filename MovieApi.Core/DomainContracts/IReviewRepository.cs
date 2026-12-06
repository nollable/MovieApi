using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.Entities;

namespace MovieApi.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        Task<int> CountByMovieIdAsync(int movieId);
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);

        Task<(IEnumerable<Review> Items, int TotalCount)> GetByMovieIdAsync(int movieId, PagingParameters paging);
    }
}
