using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Data;

namespace MovieApi.Data.Repositories;

public class MovieRepository(MovieContext context) : IMovieRepository
{
    public async Task<IEnumerable<Movie>> GetAllAsync(string? genre, int? year, string? actor)
    {
        var query = context.Movies
            .Include(m => m.Director)
            .Include(m => m.Country)
            .Include(m => m.Genres)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(m => m.Genres.Any(g => g.Name == genre));

        if (year.HasValue)
            query = query.Where(m => m.Year == year.Value);

        if (!string.IsNullOrWhiteSpace(actor))
            query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name == actor));

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<Movie?> GetAsync(int id) =>
        await context.Movies
            .Include(m => m.Director)
            .Include(m => m.Country)
            .Include(m => m.Genres)
            .Include(m => m.MovieDetails)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Movie?> GetWithDetailsAsync(int id) =>
        await context.Movies
            .Include(m => m.Director)
            .Include(m => m.Country)
            .Include(m => m.Genres)
            .Include(m => m.MovieDetails)
            .Include(m => m.Reviews)
            .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Movie?> GetForUpdateAsync(int id) =>
        await context.Movies
            .Include(m => m.Genres)
            .Include(m => m.MovieDetails)
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<bool> AnyAsync(int id) =>
        await context.Movies.AnyAsync(m => m.Id == id);

    public void Add(Movie movie) => context.Movies.Add(movie);
    public void Update(Movie movie) => context.Movies.Update(movie);
    public void Remove(Movie movie) => context.Movies.Remove(movie);
}