using MovieApi.Core.DTOs.Shared;
using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;
using MovieApi.Core.Exceptions;

namespace MovieApi.Services;

public class MovieService(IUnitOfWork uow, IMapper mapper) : IMovieService
{
    public async Task<PagedResult<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor, PagingParameters paging)
    {
        var (movies, totalCount) = await uow.Movies.GetAllAsync(genre, year, actor, paging);
        return PagedResult<MovieDto>.Create(mapper.Map<IEnumerable<MovieDto>>(movies), totalCount, paging);
    }

    public async Task<MovieDto> GetMovieAsync(int id)
    {
        var movie = await uow.Movies.GetAsync(id) ?? throw new MovieNotFoundException(id);
        return mapper.Map<MovieDto>(movie);
    }

    public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
    {
        var movie = await uow.Movies.GetWithDetailsAsync(id) ?? throw new MovieNotFoundException(id);
        return mapper.Map<MovieDetailDto>(movie);
    }

    public async Task<MovieDto> CreateAsync(MovieCreateDto dto)
    {
        var genres = await GetValidGenresAsync(dto.GenreIds, dto.DirectorId, dto.CountryId);

        var movie = mapper.Map<Movie>(dto);
        movie.Genres = genres;
        movie.MovieDetails = new MovieDetails
        {
            Synopsis = dto.Synopsis,
            Language = dto.Language,
            Budget = dto.Budget
        };

        uow.Movies.Add(movie);
        await uow.CompleteAsync();

        var created = await uow.Movies.GetAsync(movie.Id);
        return mapper.Map<MovieDto>(created);
    }

    public async Task UpdateAsync(int id, MovieUpdateDto dto)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id) ?? throw new MovieNotFoundException(id);
        var genres = await GetValidGenresAsync(dto.GenreIds, dto.DirectorId, dto.CountryId);

        mapper.Map(dto, movie);

        movie.Genres.Clear();
        foreach (var genre in genres)
            movie.Genres.Add(genre);

        movie.MovieDetails ??= new MovieDetails();
        movie.MovieDetails.Synopsis = dto.Synopsis;
        movie.MovieDetails.Language = dto.Language;
        movie.MovieDetails.Budget = dto.Budget;

        await uow.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id) ?? throw new MovieNotFoundException(id);
        uow.Movies.Remove(movie);
        await uow.CompleteAsync();
    }

    // Kontrollen som Create och Update delar. Skrivs en gång, används två gånger.
    private async Task<List<Genre>> GetValidGenresAsync(List<int> genreIds, int directorId, int countryId)
    {
        var genres = await uow.Genres.GetByIdsAsync(genreIds);
        var missing = genreIds.Except(genres.Select(g => g.Id)).ToList();
        if (missing.Count > 0)
            throw new BadRequestException($"Genre med id {string.Join(", ", missing)} finns inte.");

        if (!await uow.Directors.AnyAsync(directorId))
            throw new BadRequestException($"Regissör med id {directorId} finns inte.");

        if (!await uow.Countries.AnyAsync(countryId))
            throw new BadRequestException($"Land med id {countryId} finns inte.");

        return genres;
    }
}