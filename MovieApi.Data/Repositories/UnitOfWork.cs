using MovieApi.Core.DomainContracts;

namespace MovieApi.Data.Repositories
{
    public class UnitOfWork(MovieContext context) : IUnitOfWork
    {
        public IMovieRepository Movies { get; } = new MovieRepository(context);
        public IGenreRepository Genres { get; } = new GenreRepository(context);
        public IActorRepository Actors { get; } = new ActorRepository(context);
        public IReviewRepository Reviews { get; } = new ReviewRepository(context);
        public IDirectorRepository Directors { get; } = new DirectorRepository(context);
        public ICountryRepository Countries { get; } = new CountryRepository(context);
        public IReportRepository Reports { get; } = new ReportRepository(context);

        public async Task CompleteAsync() => await context.SaveChangesAsync();
    }
}
