using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DTOs.Movies;

namespace MovieApi.Service.Contracts
{
    public interface IMovieService
    {
        Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging);
        Task<MovieDto> GetMovieAsync(int id);
        Task<MovieDetailDto> GetMovieDetailsAsync(int id);
        Task<MovieDto> CreateAsync(MovieCreateDto dto);
        Task UpdateAsync(int id, MovieUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
