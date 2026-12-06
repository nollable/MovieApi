using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;

namespace MovieApi.Service.Contracts
{
    public interface IActorService
    {
        Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
        Task<ActorDto> GetActorAsync(int id);                         // 404 om den inte finns
        Task<ActorDto> CreateAsync(ActorCreateDto dto);
        Task UpdateAsync(int id, ActorUpdateDto dto);                 // 404 om den inte finns
        Task AddToMovieAsync(int movieId, MovieActorCreateDto dto);   // 404 film/skådis saknas, 409 redan med
    }
}
