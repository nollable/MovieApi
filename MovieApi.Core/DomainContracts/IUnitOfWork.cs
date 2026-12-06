

namespace MovieApi.Core.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IGenreRepository Genres { get; }
        IActorRepository Actors { get; }
        IReviewRepository Reviews { get; }
        ICountryRepository Countries { get; }
        IDirectorRepository Directors { get; }
        IReportRepository Reports { get; }
        Task CompleteAsync();
    }
}
