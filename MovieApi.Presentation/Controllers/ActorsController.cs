using MovieApi.Core.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

[Route("api")]
[ApiController]
public class ActorsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/actors?page=1&pageSize=10
    [HttpGet("actors")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
    {
        return Ok(await serviceManager.ActorService.GetActorsAsync(paging));
    }

    // GET: api/actors/5
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await serviceManager.ActorService.GetActorAsync(id);
        if (actor is null) return NotFound();
        return Ok(actor);
    }

    // POST: api/actors
    [HttpPost("actors")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        // Ingen if: att skapa en skådespelare kan inte misslyckas på ett sätt servicen känner till
        var actor = await serviceManager.ActorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
    }

    // PUT: api/actors/5
    [HttpPut("actors/{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        var updated = await serviceManager.ActorService.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // POST: api/movies/5/actors
    // Body: { "actorId": 4, "role": "Main antagonist" }
    [HttpPost("movies/{movieId}/actors")]
    public async Task<IActionResult> AddActorToMovie(int movieId, MovieActorCreateDto dto)
    {
        // Två olika kockar via samma receptionist
        if (!await serviceManager.MovieService.ExistsAsync(movieId))
            return NotFound("Filmen finns inte.");

        if (!await serviceManager.ActorService.ExistsAsync(dto.ActorId))
            return NotFound("Skådespelaren finns inte.");

        var added = await serviceManager.ActorService.AddToMovieAsync(movieId, dto);
        if (!added) return Conflict("Skådespelaren är redan med i filmen.");

        return NoContent();
    }
}
