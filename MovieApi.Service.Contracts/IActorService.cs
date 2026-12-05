using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;

namespace MovieApi.Service.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetActorsAsync();
        Task<ActorDto?> GetActorAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<ActorDto> CreateAsync(ActorCreateDto dto);
        Task<bool> UpdateAsync(int id, ActorUpdateDto dto);
        Task<bool> AddToMovieAsync(int movieId, MovieActorCreateDto dto); // false = redan med
    }
}
