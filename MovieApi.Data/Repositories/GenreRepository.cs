using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;

namespace MovieApi.Data.Repositories
{
    public class GenreRepository(MovieContext context) : IGenreRepository
    {
        public async Task<IEnumerable<Genre>> GetAllAsync() => await context.Genres.ToListAsync();
        public async Task<Genre?> GetAsync(int id) => await context.Genres.FindAsync(id);
        public async Task<bool> AnyAsync(int id) => await context.Genres.AnyAsync(g => g.Id == id);
        public void Add(Genre genre) => context.Genres.Add(genre);
        public void Update(Genre genre) => context.Genres.Update(genre);
        public void Remove(Genre genre) => context.Genres.Remove(genre);

        public async Task<List<Genre>> GetByIdsAsync(IEnumerable<int> ids) =>
            await context.Genres.Where(g => ids.Contains(g.Id)).ToListAsync();
    }
}
