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
        => Ok(await serviceManager.MovieService.GetMovieAsync(id));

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

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await serviceManager.MovieService.DeleteAsync(id);
        return NoContent();
    }
}
