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
        Task<MoviePatchDto> GetForPatchAsync(int id);          // 404 om filmen saknas
        Task ApplyPatchAsync(int id, MoviePatchDto dto);       // 409 titel, 422 dokumentär
        Task UpdateAsync(int id, MovieUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
