using MovieApi.Core.DTOs.Shared;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Data;

namespace MovieApi.Data.Repositories;

public class MovieRepository(MovieContext context) : IMovieRepository
{
    public async Task<(IEnumerable<Movie> Items, int TotalCount)> GetAllAsync(string? genre, int? year, string? actor, PagingParameters paging)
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

        // 1. Räkna ALLA som matchar filtret, innan vi delar upp i sidor
        var totalCount = await query.CountAsync();

        // 2. Hämta bara en sida. OrderBy behövs så att ordningen är densamma varje gång
        var items = await query
            .OrderBy(m => m.Id)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .AsNoTracking()
            .ToListAsync();

        return (items, totalCount);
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

    // SQL Server skiljer normalt inte på stora och små bokstäver, så "the matrix" räknas som samma titel som "The Matrix"
    public async Task<bool> TitleExistsAsync(string title, int? excludeId = null) =>
        await context.Movies.AnyAsync(m => m.Title == title && (excludeId == null || m.Id != excludeId));

    public void Add(Movie movie) => context.Movies.Add(movie);
    public void Update(Movie movie) => context.Movies.Update(movie);
    public void Remove(Movie movie) => context.Movies.Remove(movie);
}