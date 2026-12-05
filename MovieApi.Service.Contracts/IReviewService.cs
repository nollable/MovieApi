using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DTOs.Reviews;

namespace MovieApi.Service.Contracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters paging);
        Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
