using MovieApi.Core.DomainContracts;

namespace MovieApi.Data.Repositories
{
    public class UnitOfWork(MovieContext context) : IUnitOfWork
    {
        public IMovieRepository Movies { get; } = new MovieRepository(context);
        public IGenreRepository Genres { get; } = new GenreRepository(context);
        public IActorRepository Actors { get; } = new ActorRepository(context);
        
        public async Task CompleteAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
