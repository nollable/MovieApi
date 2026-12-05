using MovieApi.Core.DTOs.Shared;
using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;

namespace MovieApi.Services;

public class MovieService(IUnitOfWork uow, IMapper mapper) : IMovieService
{
    public async Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging)
    {
        var (movies, totalCount) = await uow.Movies.GetAllAsync(genre, year, actor, paging);
        return PagedResult<MovieDto>.Create(mapper.Map<IEnumerable<MovieDto>>(movies), totalCount, paging);
    }

    public async Task<MovieDto?> GetMovieAsync(int id)
    {
        var movie = await uow.Movies.GetAsync(id);
        return movie is null ? null : mapper.Map<MovieDto>(movie);
    }

    public async Task<MovieDetailDto?> GetMovieDetailsAsync(int id)
    {
        var movie = await uow.Movies.GetWithDetailsAsync(id);
        return movie is null ? null : mapper.Map<MovieDetailDto>(movie);
    }

    public Task<bool> ExistsAsync(int id) => uow.Movies.AnyAsync(id);

    public async Task<MovieDto?> CreateAsync(MovieCreateDto dto)
    {
        // 1. Kontrollera att allt vi pekar på finns
        var genres = await uow.Genres.GetByIdsAsync(dto.GenreIds);
        if (genres.Count != dto.GenreIds.Distinct().Count()) return null;
        if (!await uow.Directors.AnyAsync(dto.DirectorId)) return null;
        if (!await uow.Countries.AnyAsync(dto.CountryId)) return null;

        // 2. Packa upp kartongen till en film
        var movie = mapper.Map<Movie>(dto);
        movie.Genres = genres;
        movie.MovieDetails = new MovieDetails
        {
            Synopsis = dto.Synopsis,
            Language = dto.Language,
            Budget = dto.Budget
        };

        // 3. Spara
        uow.Movies.Add(movie);
        await uow.CompleteAsync();

        // 4. Hämta igen med regissör/land så DTO:n blir komplett
        var created = await uow.Movies.GetAsync(movie.Id);
        return mapper.Map<MovieDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, MovieUpdateDto dto)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id);
        if (movie is null) return false;

        var genres = await uow.Genres.GetByIdsAsync(dto.GenreIds);
        if (genres.Count != dto.GenreIds.Distinct().Count()) return false;
        if (!await uow.Directors.AnyAsync(dto.DirectorId)) return false;
        if (!await uow.Countries.AnyAsync(dto.CountryId)) return false;

        mapper.Map(dto, movie); // skriver över Title, Year, Duration, DirectorId, CountryId

        movie.Genres.Clear();
        foreach (var genre in genres)
            movie.Genres.Add(genre);

        movie.MovieDetails ??= new MovieDetails();
        movie.MovieDetails.Synopsis = dto.Synopsis;
        movie.MovieDetails.Language = dto.Language;
        movie.MovieDetails.Budget = dto.Budget;

        await uow.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id);
        if (movie is null) return false;

        uow.Movies.Remove(movie);
        await uow.CompleteAsync();
        return true;
    }
}