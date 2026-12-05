using MovieApi.Core.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

// Servitören: tar emot beställningen, frågar receptionisten (IServiceManager)
// och översätter svaret till HTTP. Ingen logik, ingen databas, ingen mappning.
[Route("api/[controller]")]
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

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await serviceManager.MovieService.GetMovieAsync(id);
        if (movie is null) return NotFound();
        return Ok(movie);
    }

    // GET: api/Movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await serviceManager.MovieService.GetMovieDetailsAsync(id);
        if (movie is null) return NotFound();
        return Ok(movie);
    }

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var (movie, error) = await serviceManager.MovieService.CreateAsync(dto);
        if (error is not null)
            return Problem(
                title: "Filmen kunde inte skapas",
                detail: error,
                statusCode: 400);

        return CreatedAtAction(nameof(GetMovie), new { id = movie!.Id }, movie);
    }

    // PUT: api/Movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        // Tillfälligt: servicen kan bara svara true/false, så vi frågar först om filmen finns
        // för att kunna skilja 404 från 400. Försvinner i Del 9 (felhantering).
        if (!await serviceManager.MovieService.ExistsAsync(id))
            return NotFound();

        var updated = await serviceManager.MovieService.UpdateAsync(id, dto);
        if (!updated)
            return BadRequest("En eller flera genrer, regissören eller landet finns inte.");

        return NoContent();
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await serviceManager.MovieService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
