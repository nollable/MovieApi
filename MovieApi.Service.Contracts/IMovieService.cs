using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DTOs.Movies;

namespace MovieApi.Service.Contracts
{
    public interface IMovieService
    {
        Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging);
        Task<MovieDto?> GetMovieAsync(int id);
        Task<MovieDetailDto?> GetMovieDetailsAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<MovieDto?> CreateAsync(MovieCreateDto dto);      // null = genre/regissör/land finns inte
        Task<bool> UpdateAsync(int id, MovieUpdateDto dto);    // false = ogiltig data
        Task<bool> DeleteAsync(int id);                        // false = fanns inte
    }
}
