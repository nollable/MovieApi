using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.Entities;

namespace MovieApi.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<(IEnumerable<Actor> Items, int TotalCount)> GetAllAsync(PagingParameters paging);
        Task<Actor?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);

        Task<bool> IsInMovieAsync(int movieId, int actorId);
        Task<int> CountInMovieAsync(int movieId);
        void AddToMovie(MovieActor movieActor);
    }
}
