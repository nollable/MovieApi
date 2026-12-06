using MovieApi.Core.DTOs.Shared;
using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Entities;
using MovieApi.Core.Exceptions;
using MovieApi.Service.Contracts;

namespace MovieApi.Services;

public class ActorService(IUnitOfWork uow, IMapper mapper) : IActorService
{
    public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
    {
        var (actors, totalCount) = await uow.Actors.GetAllAsync(paging);
        return PagedResult<ActorDto>.Create(mapper.Map<IEnumerable<ActorDto>>(actors), totalCount, paging);
    }

    public async Task<ActorDto> GetActorAsync(int id)
    {
        var actor = await uow.Actors.GetAsync(id) ?? throw new ActorNotFoundException(id);
        return mapper.Map<ActorDto>(actor);
    }

    public async Task<ActorDto> CreateAsync(ActorCreateDto dto)
    {
        var actor = mapper.Map<Actor>(dto);
        uow.Actors.Add(actor);
        await uow.CompleteAsync();
        return mapper.Map<ActorDto>(actor); // actor.Id är ifyllt efter sparning
    }

    public async Task UpdateAsync(int id, ActorUpdateDto dto)
    {
        var actor = await uow.Actors.GetAsync(id) ?? throw new ActorNotFoundException(id);

        mapper.Map(dto, actor);
        await uow.CompleteAsync();
    }

    public async Task AddToMovieAsync(int movieId, MovieActorCreateDto dto)
    {
        // GetAsync i stället för AnyAsync: vi behöver filmens genrer för dokumentärregeln
        var movie = await uow.Movies.GetAsync(movieId) ?? throw new MovieNotFoundException(movieId);

        if (!await uow.Actors.AnyAsync(dto.ActorId))
            throw new ActorNotFoundException(dto.ActorId);

        if (await uow.Actors.IsInMovieAsync(movieId, dto.ActorId))
            throw new ConflictException($"Skådespelare med id {dto.ActorId} är redan med i film med id {movieId}.");

        // Regel 5: en dokumentär får max ha 10 skådespelare
        if (BusinessRules.IsDocumentary(movie.Genres)
            && await uow.Actors.CountInMovieAsync(movieId) >= BusinessRules.MaxDocumentaryActors)
            throw new BusinessRuleException(
                $"En dokumentär får max ha {BusinessRules.MaxDocumentaryActors} skådespelare.");

        var movieActor = mapper.Map<MovieActor>(dto); // ActorId + Role
        movieActor.MovieId = movieId;                 // från URL:en

        uow.Actors.AddToMovie(movieActor);
        await uow.CompleteAsync();
    }
}