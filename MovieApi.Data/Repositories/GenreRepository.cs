using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Entities;
using MovieApi.Core.DomainContracts;

namespace MovieApi.Data.Repositories
{
    public class GenreRepository(MovieContext context) : IGenreRepository
    {
        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await context.Genres.ToListAsync();
        }
        public async Task<Genre?> GetAsync(int id)
        {
            return await context.Genres.FindAsync(id);
        }
        public async Task<bool> AnyAsync(int id)
        {
            return await context.Genres.AnyAsync(g => g.Id == id);
        }
        public void Add(Genre genre) => context.Genres.Add(genre);
        public void Update(Genre genre) => context.Genres.Update(genre);
        public void Remove(Genre genre) => context.Genres.Remove(genre);
    }

}
