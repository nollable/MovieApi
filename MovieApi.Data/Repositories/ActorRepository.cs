using MovieApi.Core.DTOs.Shared;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Data.Repositories
{
    public class ActorRepository(MovieContext context) : IActorRepository
    {
        public async Task<(IEnumerable<Actor> Items, int TotalCount)> GetAllAsync(PagingParameters paging)
        {
            var totalCount = await context.Actors.CountAsync();
            var items = await context.Actors
                .OrderBy(a => a.Id)
                .Skip((paging.Page - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .AsNoTracking()
                .ToListAsync();
            return (items, totalCount);
        }
        public async Task<Actor?> GetAsync(int id) => await context.Actors.FindAsync(id);
        public async Task<bool> AnyAsync(int id) => await context.Actors.AnyAsync(a => a.Id == id);
        public void Add(Actor actor) => context.Actors.Add(actor);
        public void Update(Actor actor) => context.Actors.Update(actor);
        public void Remove(Actor actor) => context.Actors.Remove(actor);

        public async Task<bool> IsInMovieAsync(int movieId, int actorId) =>
            await context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);
        public async Task<int> CountInMovieAsync(int movieId) =>
            await context.MovieActors.CountAsync(ma => ma.MovieId == movieId);
        public void AddToMovie(MovieActor movieActor) => context.MovieActors.Add(movieActor);
    }
}
