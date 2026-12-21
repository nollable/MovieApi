using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Shared;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Skådespelare och vilka filmer de är med i.
/// </summary>
[Route("api")]
[ApiController]
public class ActorsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/actors?page=1&pageSize=10
    /// <summary>
    /// Hämtar skådespelare, sida för sida.
    /// </summary>
    /// <param name="paging">Sidnummer och antal per sida (standard 10, max 100).</param>
    /// <response code="200">En sida med skådespelare.</response>
    [HttpGet("actors")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
    {
        return Ok(await serviceManager.ActorService.GetActorsAsync(paging));
    }

    // GET: api/actors/5
    /// <summary>
    /// Hämtar en skådespelare.
    /// </summary>
    /// <param name="id">Skådespelarens id.</param>
    /// <response code="200">Skådespelaren hittades.</response>
    /// <response code="404">Ingen skådespelare med det id:t.</response>
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
        => Ok(await serviceManager.ActorService.GetActorAsync(id));

    // POST: api/actors
    /// <summary>
    /// Skapar en ny skådespelare.
    /// </summary>
    /// <param name="dto">Skådespelaren som ska skapas.</param>
    /// <response code="201">Skådespelaren skapades.</response>
    /// <response code="400">Något fält är felaktigt.</response>
    [Authorize(Roles = "Admin")]
    [HttpPost("actors")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        // Ingen if: att skapa en skådespelare kan inte misslyckas på ett sätt servicen känner till
        var actor = await serviceManager.ActorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
    }

    // PUT: api/actors/5
    /// <summary>
    /// Uppdaterar en skådespelare.
    /// </summary>
    /// <param name="id">Skådespelarens id.</param>
    /// <param name="dto">De nya uppgifterna.</param>
    /// <response code="204">Skådespelaren uppdaterades.</response>
    /// <response code="400">Något fält är felaktigt.</response>
    /// <response code="404">Ingen skådespelare med det id:t.</response>
    [Authorize(Roles = "Admin")]
    [HttpPut("actors/{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        await serviceManager.ActorService.UpdateAsync(id, dto);
        return NoContent();
    }

    // POST: api/movies/5/actors
    // Body: { "actorId": 4, "role": "Main antagonist" }
    /// <summary>
    /// Lägger till en skådespelare i en film, med en roll.
    /// </summary>
    /// <remarks>
    /// Exempel på body:
    ///
    ///     { "actorId": 4, "role": "Main antagonist" }
    ///
    /// En dokumentär får ha max 10 skådespelare.
    /// </remarks>
    /// <param name="movieId">Filmens id.</param>
    /// <param name="dto">Skådespelarens id och rollen.</param>
    /// <response code="204">Skådespelaren lades till i filmen.</response>
    /// <response code="404">Filmen eller skådespelaren finns inte.</response>
    /// <response code="409">Skådespelaren är redan med i filmen.</response>
    /// <response code="422">Dokumentären har redan max antal skådespelare.</response>
    [Authorize(Roles = "Admin")]
    [HttpPost("movies/{movieId}/actors")]
    public async Task<IActionResult> AddActorToMovie(int movieId, MovieActorCreateDto dto)
    {
        // Servicen kontrollerar film, skådespelare och dubbletter. Fel fångas av ExceptionMiddleware.
        await serviceManager.ActorService.AddToMovieAsync(movieId, dto);
        return NoContent();
    }
}
