using MovieApi.Core.DTOs.Shared;
using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;

namespace MovieApi.Services;

public class ActorService(IUnitOfWork uow, IMapper mapper) : IActorService
{
    public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
    {
        var (actors, totalCount) = await uow.Actors.GetAllAsync(paging);
        return PagedResult<ActorDto>.Create(mapper.Map<IEnumerable<ActorDto>>(actors), totalCount, paging);
    }

    public async Task<ActorDto?> GetActorAsync(int id)
    {
        var actor = await uow.Actors.GetAsync(id);
        return actor is null ? null : mapper.Map<ActorDto>(actor);
    }

    public Task<bool> ExistsAsync(int id) => uow.Actors.AnyAsync(id);

    public async Task<ActorDto> CreateAsync(ActorCreateDto dto)
    {
        var actor = mapper.Map<Actor>(dto);
        uow.Actors.Add(actor);
        await uow.CompleteAsync();
        return mapper.Map<ActorDto>(actor); // actor.Id är ifyllt efter sparning
    }

    public async Task<bool> UpdateAsync(int id, ActorUpdateDto dto)
    {
        var actor = await uow.Actors.GetAsync(id);
        if (actor is null) return false;

        mapper.Map(dto, actor);
        await uow.CompleteAsync();
        return true;
    }

    public async Task<bool> AddToMovieAsync(int movieId, MovieActorCreateDto dto)
    {
        if (await uow.Actors.IsInMovieAsync(movieId, dto.ActorId)) return false;

        var movieActor = mapper.Map<MovieActor>(dto); // ActorId + Role
        movieActor.MovieId = movieId;                 // från URL:en

        uow.Actors.AddToMovie(movieActor);
        await uow.CompleteAsync();
        return true;
    }
}