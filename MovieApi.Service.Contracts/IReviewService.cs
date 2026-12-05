using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DTOs.Reviews;

namespace MovieApi.Service.Contracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters paging); // 404 om filmen saknas
        Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);                      // 404 om filmen saknas
        Task DeleteAsync(int id);                                                           // 404 om recensionen saknas
    }
}
