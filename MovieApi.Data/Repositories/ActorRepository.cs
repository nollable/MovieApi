using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Data.Repositories
{
    public class ActorRepository(MovieContext context) : IActorRepository
    {
        public async Task<IEnumerable<Actor>> GetAllAsync() => await context.Actors.ToListAsync();
        public async Task<Actor?> GetAsync(int id) => await context.Actors.FindAsync(id);
        public async Task<bool> AnyAsync(int id) => await context.Actors.AnyAsync(a => a.Id == id);
        public void Add(Actor actor) => context.Actors.Add(actor);
        public void Update(Actor actor) => context.Actors.Update(actor);
        public void Remove(Actor actor) => context.Actors.Remove(actor);

        public async Task<bool> IsInMovieAsync(int movieId, int actorId) =>
            await context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);
        public void AddToMovie(MovieActor movieActor) => context.MovieActors.Add(movieActor);
    }
}
