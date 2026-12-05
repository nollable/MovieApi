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

        // Regel 6: titeln måste vara unik
        if (await uow.Movies.TitleExistsAsync(dto.Title))
            throw new ConflictException($"Det finns redan en film med titeln \"{dto.Title}\".");

        // Regel 5: dokumentärens budget
        EnsureDocumentaryBudget(genres, dto.Budget);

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

        // Regel 6: titeln måste vara unik, men filmen får behålla sin egen titel
        if (await uow.Movies.TitleExistsAsync(dto.Title, excludeId: id))
            throw new ConflictException($"Det finns redan en film med titeln \"{dto.Title}\".");

        // Regel 4: ett ändrat år kan göra filmen äldre än 20 år
        await EnsureReviewLimitForYearAsync(id, dto.Year);

        // Regel 5: om filmen blir (eller är) en dokumentär gäller budget- och skådespelargränsen
        EnsureDocumentaryBudget(genres, dto.Budget);
        if (BusinessRules.IsDocumentary(genres)
            && await uow.Actors.CountInMovieAsync(id) > BusinessRules.MaxDocumentaryActors)
            throw new BusinessRuleException(
                $"En dokumentär får max ha {BusinessRules.MaxDocumentaryActors} skådespelare. Ta bort skådespelare innan filmen görs till dokumentär.");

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

    // Steg 1: packa filmen som en DTO som controllern kan patcha
    public async Task<MoviePatchDto> GetForPatchAsync(int id)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id) ?? throw new MovieNotFoundException(id);
        return mapper.Map<MoviePatchDto>(movie);
    }

    // Steg 4: packa upp den patchade DTO:n, kör affärsreglerna och spara
    public async Task ApplyPatchAsync(int id, MoviePatchDto dto)
    {
        var movie = await uow.Movies.GetForUpdateAsync(id) ?? throw new MovieNotFoundException(id);

        // Regel 6: samma kontroll som i PUT, så att PATCH inte kan kringgå den
        if (await uow.Movies.TitleExistsAsync(dto.Title, excludeId: id))
            throw new ConflictException($"Det finns redan en film med titeln \"{dto.Title}\".");

        // Regel 5: genrerna ändras inte via PATCH, så vi kollar mot filmens nuvarande genrer
        EnsureDocumentaryBudget(movie.Genres, dto.Budget);

        // Regel 4: ett ändrat år kan göra filmen äldre än 20 år
        await EnsureReviewLimitForYearAsync(id, dto.Year);

        mapper.Map(dto, movie); // Title, Year, Duration

        movie.MovieDetails ??= new MovieDetails();
        movie.MovieDetails.Synopsis = dto.Synopsis;
        movie.MovieDetails.Language = dto.Language;
        movie.MovieDetails.Budget = dto.Budget;

        await uow.CompleteAsync();
    }

    // Regel 4: om filmen (efter ändringen) är äldre än 20 år får den inte redan ha fler än 5 recensioner
    private async Task EnsureReviewLimitForYearAsync(int movieId, int year)
    {
        if (BusinessRules.IsOldMovie(year)
            && await uow.Reviews.CountByMovieIdAsync(movieId) > BusinessRules.MaxReviewsOldMovie)
            throw new BusinessRuleException(
                $"Filmer äldre än {BusinessRules.OldMovieAgeYears} år får max ha {BusinessRules.MaxReviewsOldMovie} recensioner. Ta bort recensioner innan året ändras.");
    }

    private static void EnsureDocumentaryBudget(IEnumerable<Genre> genres, decimal budget)
    {
        if (BusinessRules.IsDocumentary(genres) && budget > BusinessRules.MaxDocumentaryBudget)
            throw new BusinessRuleException(
                $"En dokumentär får max ha en budget på {BusinessRules.MaxDocumentaryBudget:N0}.");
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