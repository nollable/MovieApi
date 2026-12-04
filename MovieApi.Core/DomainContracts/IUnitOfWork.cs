

namespace MovieApi.Core.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IGenreRepository Genres { get; }
        IActorRepository Actors { get; }
        
        Task CompleteAsync();
    }
}
