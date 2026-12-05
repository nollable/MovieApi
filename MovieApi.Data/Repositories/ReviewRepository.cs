using MovieApi.Core.DTOs.Shared;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Data.Repositories
{
    public class ReviewRepository(MovieContext context) : IReviewRepository
    {
        public async Task<IEnumerable<Review>> GetAllAsync() => await context.Reviews.ToListAsync();
        public async Task<Review?> GetAsync(int id) => await context.Reviews.FindAsync(id);
        public async Task<bool> AnyAsync(int id) => await context.Reviews.AnyAsync(r => r.Id == id);
        public async Task<int> CountByMovieIdAsync(int movieId) => await context.Reviews.CountAsync(r => r.MovieId == movieId);
        public void Add(Review review) => context.Reviews.Add(review);
        public void Update(Review review) => context.Reviews.Update(review);
        public void Remove(Review review) => context.Reviews.Remove(review);

        public async Task<(IEnumerable<Review> Items, int TotalCount)> GetByMovieIdAsync(int movieId, PagingParameters paging)
        {
            var query = context.Reviews.Where(r => r.MovieId == movieId);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(r => r.Id)
                .Skip((paging.Page - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .AsNoTracking()
                .ToListAsync();
            return (items, totalCount);
        }
    }
}
