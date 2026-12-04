using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Data;

namespace MovieApi.Data.Repositories;

public class MovieRepository(MovieContext context) : IMovieRepository
{
    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        return await context.Movies.ToListAsync();
    }

    public async Task<Movie?> GetAsync(int id)
    {
        return await context.Movies.FindAsync(id);
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await context.Movies.AnyAsync(m => m.Id == id);
    }

    public void Add(Movie movie) => context.Movies.Add(movie);

    public void Update(Movie movie) => context.Movies.Update(movie);

    public void Remove(Movie movie) => context.Movies.Remove(movie);
}