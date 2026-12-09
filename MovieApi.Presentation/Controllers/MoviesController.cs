using Asp.Versioning;
using MovieApi.Core.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace MovieApi.Presentation.Controllers;

// Servitören: tar emot beställningen, frågar receptionisten (IServiceManager)
// och översätter svaret till HTTP. Ingen logik, ingen databas, ingen mappning.
// Versionen ligger i URL:en: api/v1/movies, api/v2/movies.
// Actions utan [MapToApiVersion] gäller för båda versionerna.
[Route("api/v{version:apiVersion}/movies")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[ApiController]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/Movies
    // GET: api/Movies?genre=Drama&year=1994&actor=Tom+Hanks
    // GET: api/Movies?page=2&pageSize=20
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
    [HttpGet("{id}")]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
        => Ok(await serviceManager.MovieService.GetMovieAsync(id));

    // GET: api/v2/Movies/5
    // v2 returnerar filmen med detaljer, recensioner och skådespelare direkt.
    // Svaret får en annan form än i v1, därför en ny version i stället för att ändra v1.
    [HttpGet("{id}")]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieV2(int id)
        => Ok(await serviceManager.MovieService.GetMovieDetailsAsync(id));

    // GET: api/Movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        => Ok(await serviceManager.MovieService.GetMovieDetailsAsync(id));

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var movie = await serviceManager.MovieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    // PUT: api/Movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    // PATCH: api/Movies/5
    // Content-Type: application/json-patch+json
    // Body: [ { "op": "replace", "path": "/budget", "value": 70000000 } ]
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
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await serviceManager.MovieService.DeleteAsync(id);
        return NoContent();
    }
}
