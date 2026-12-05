using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Reports;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

[Route("api/reports")]
[ApiController]
public class ReportsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/reports/genres/popular
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenrePopularityDto>>> GetPopularGenres()
        => Ok(await serviceManager.ReportService.GetPopularGenresAsync());

    // GET: api/reports/movies/with-most-reviews
    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieReviewCountDto>> GetMoviesWithMostReviews()
    {
        var result = await serviceManager.ReportService.GetMovieWithMostReviewsAsync();
        if (result is null) return NotFound();
        return Ok(result);
    }

    // GET: api/reports/movies/longest-per-country
    [HttpGet("movies/longest-per-country")]
    public async Task<ActionResult<IEnumerable<MovieDurationDto>>> GetLongestMoviesPerCountry()
        => Ok(await serviceManager.ReportService.GetLongestMoviesPerCountryAsync());

    // GET: api/reports/actors/most-active
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
        => Ok(await serviceManager.ReportService.GetMostActiveActorsAsync());

    // GET: api/reports/movies/average-ratings
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingsDto>>> GetAverageRatingGenre()
        => Ok(await serviceManager.ReportService.GetAverageRatingPerGenreAsync());

    // GET: api/reports/movies/top5pergenre
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreTopMoviesDto>>> GetTop5PerGenre()
        => Ok(await serviceManager.ReportService.GetTop5PerGenreAsync());
}
