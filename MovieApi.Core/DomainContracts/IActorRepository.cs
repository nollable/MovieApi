using MovieApi.Core.Entities;

namespace MovieApi.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);

        Task<bool> IsInMovieAsync(int movieId, int actorId);
        void AddToMovie(MovieActor movieActor);
    }
}
