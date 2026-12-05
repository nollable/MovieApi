using MovieApi.Core.DTOs.Shared;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<(IEnumerable<Movie> Items, int TotalCount)> GetAllAsync(string? genre, int? year, string? actor, PagingParameters paging);
        Task<Movie?> GetAsync(int id);              // Director, Country, Genres
        Task<Movie?> GetWithDetailsAsync(int id);   // allt, för /details
        Task<Movie?> GetForUpdateAsync(int id);     // Genres + MovieDetails, för PUT
        Task<bool> AnyAsync(int id);
        Task<bool> TitleExistsAsync(string title, int? excludeId = null); // excludeId: filmen som uppdateras
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}
