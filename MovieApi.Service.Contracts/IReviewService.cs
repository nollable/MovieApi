using MovieApi.Core.DTOs.Reviews;

namespace MovieApi.Service.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetReviewsAsync(int movieId);
        Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
