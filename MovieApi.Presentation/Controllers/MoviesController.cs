using Asp.Versioning;
using MovieApi.Core.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace MovieApi.Presentation.Controllers;

// Servitören: tar emot beställningen, frågar receptionisten (IServiceManager)
// och översätter svaret till HTTP. Ingen logik, ingen databas, ingen mappning.

/// <summary>
/// Skapa, läsa, uppdatera och ta bort filmer.
/// </summary>
/// <remarks>
/// Finns i v1 och v2. Endpoints utan egen version gäller för båda.
/// </remarks>
[Route("api/v{version:apiVersion}/movies")]
[Route("api/v{version:apiVersion}/movies")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/Movies
    // GET: api/Movies?genre=Drama&year=1994&actor=Tom+Hanks
    // GET: api/Movies?page=2&pageSize=20

    /// <summary>
    /// Hämtar filmer, med valfri filtrering och sidindelning.
    /// </summary>
    /// <remarks>
    /// Alla filter är valfria och kan kombineras. Exempel:
    ///
    ///     GET api/v1/movies?genre=Drama&amp;year=1994&amp;actor=Tom Hanks
    ///     GET api/v1/movies?page=2&amp;pageSize=20
    /// </remarks>
    /// <param name="genre">Genrens namn, t.ex. Drama.</param>
    /// <param name="year">Utgivningsår.</param>
    /// <param name="actor">Skådespelarens namn.</param>
    /// <param name="paging">Sidnummer och antal per sida.</param>
    /// <response code="200">En sida med filmer.</response>
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
            [FromQuery] string? genre,
        [FromQuery] int? year,
        [FromQuery] string? actor,
        [FromQuery] PagingParameters paging) // [FromQuery] krävs, annars letar ASP.NET efter objektet i bodyn
    {
        return Ok(await serviceManager.MovieService.GetMoviesAsync(genre, year, actor, paging));
    }

    // GET: api/v1/Movies/5
    /// <summary>
    /// Hämtar en film (v1).
    /// </summary>
    /// <param name="id">Filmens id.</param>
    /// <response code="200">Filmen hittades.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    [HttpGet("{id}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
            => Ok(await serviceManager.MovieService.GetMovieAsync(id));


    // GET: api/v2/Movies/5
    // v2 returnerar filmen med detaljer, recensioner och skådespelare direkt.
    // Svaret får en annan form än i v1, därför en ny version i stället för att ändra v1.
    /// <summary>
    /// Hämtar en film med detaljer, recensioner och skådespelare (v2).
    /// </summary>
    /// <remarks>
    /// Svaret har en annan form än i v1. Därför en ny version
    /// istället för att ändra v1, så att gamla klienter inte går sönder.
    /// </remarks>
    /// <param name="id">Filmens id.</param>
    /// <response code="200">Filmen hittades.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    [HttpGet("{id}")]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieV2(int id)
            => Ok(await serviceManager.MovieService.GetMovieDetailsAsync(id));

    // GET: api/Movies/5/details
    /// <summary>
    /// Hämtar en film med detaljer, recensioner och skådespelare.
    /// </summary>
    /// <remarks>
    /// Samma svar som v2 av GET api/v{version}/movies/{id}, men finns i båda versionerna.
    /// </remarks>
    /// <param name="id">Filmens id.</param>
    /// <response code="200">Filmen hittades.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        => Ok(await serviceManager.MovieService.GetMovieDetailsAsync(id));

    // POST: api/Movies
    /// <summary>
    /// Skapar en ny film.
    /// </summary>
    /// <remarks>
    /// Filmens detaljer (synopsis, språk, budget) skapas samtidigt.
    /// </remarks>
    /// <param name="dto">Filmen som ska skapas.</param>
    /// <response code="201">Filmen skapades. Location-headern pekar på den nya filmen.</response>
    /// <response code="400">Något fält är felaktigt, eller genre, regissör eller land finns inte.</response>
    /// <response code="409">Det finns redan en film med samma titel.</response>
    /// <response code="422">Bryter mot en affärsregel, t.ex. för hög budget för en dokumentär.</response>
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var movie = await serviceManager.MovieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    // PUT: api/Movies/5
    /// <summary>
    /// Uppdaterar en film.
    /// </summary>
    /// <param name="id">Filmens id.</param>
    /// <param name="dto">Filmen som ska uppdateras.</param>
    /// <response code="204">Filmen uppdaterades.</response>
    /// <response code="400">Något fält är felaktigt.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    /// <response code="409">Det finns redan en annan film med samma titel.</response>
    /// <response code="422">Bryter mot en affärsregel, t.ex. för många recensioner för en äldre film.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    // PATCH: api/Movies/5
    // Content-Type: application/json-patch+json
    // Body: [ { "op": "replace", "path": "/budget", "value": 70000000 } ]
    /// <summary>
    /// Uppdaterar enstaka fält på en film.
    /// </summary>
    /// <remarks>
    /// Använder JSON Patch. Content-Type ska vara application/json-patch+json.
    ///
    ///     [ { "op": "replace", "path": "/budget", "value": 70000000 } ]
    /// </remarks>
    /// <param name="id">Filmens id.</param>
    /// <param name="patchDocument">Ändringarna som ska göras.</param>
    /// <response code="204">Filmen uppdaterades.</response>
    /// <response code="400">Ogiltig patch eller ogiltigt värde.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    /// <response code="409">Det finns redan en annan film med samma titel.</response>
    /// <response code="422">Bryter mot en affärsregel.</response>
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        // 1. Hämta filmen som DTO (servicen kastar 404 om den saknas)
        var dto = await serviceManager.MovieService.GetForPatchAsync(id);

        // 2. Lägg rättelselappen på DTO:n. Ogiltiga operationer, t.ex. ett fält
        //    som inte finns, hamnar i ModelState i stället för att krascha.
        patchDocument.ApplyTo(dto, error =>
            ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "patch", error.ErrorMessage));

        // 3. Validera resultatet mot attributen i MoviePatchDto
        if (!ModelState.IsValid || !TryValidateModel(dto))
            return ValidationProblem(ModelState);

        // 4. Låt servicen köra affärsreglerna och spara
        await serviceManager.MovieService.ApplyPatchAsync(id, dto);
        return NoContent();
    }

    // DELETE: api/Movies/5
    /// <summary>
    /// Tar bort en film.
    /// </summary>
    /// <param name="id">Filmens id.</param>
    /// <response code="204">Filmen togs bort.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await serviceManager.MovieService.DeleteAsync(id);
        return NoContent();
    }
}
