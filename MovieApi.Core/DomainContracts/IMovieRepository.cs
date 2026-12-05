using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync(string? genre, int? year, string? actor);
        Task<Movie?> GetAsync(int id);              // Director, Country, Genres
        Task<Movie?> GetWithDetailsAsync(int id);   // allt, för /details
        Task<Movie?> GetForUpdateAsync(int id);     // Genres + MovieDetails, för PUT
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}
