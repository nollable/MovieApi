using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Reports;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Färdiga rapporter och statistik om filmer, genrer och skådespelare.
/// </summary>
[Route("api/reports")]
[ApiController]
public class ReportsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/reports/genres/popular
    /// <summary>
    /// Genrer sorterade efter hur många filmer de har, flest först.
    /// </summary>
    /// <response code="200">Listan med genrer.</response>
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenrePopularityDto>>> GetPopularGenres()
        => Ok(await serviceManager.ReportService.GetPopularGenresAsync());

    // GET: api/reports/movies/with-most-reviews
    /// <summary>
    /// Filmen som har flest recensioner.
    /// </summary>
    /// <response code="200">Filmen och antalet recensioner.</response>
    /// <response code="404">Det finns inga recensioner än.</response>
    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieReviewCountDto>> GetMoviesWithMostReviews()
        => Ok(await serviceManager.ReportService.GetMovieWithMostReviewsAsync());

    // GET: api/reports/movies/longest-per-country
    /// <summary>
    /// Den längsta filmen från varje land, längst först.
    /// </summary>
    /// <response code="200">En film per land.</response>
    [HttpGet("movies/longest-per-country")]
    public async Task<ActionResult<IEnumerable<MovieDurationDto>>> GetLongestMoviesPerCountry()
        => Ok(await serviceManager.ReportService.GetLongestMoviesPerCountryAsync());

    // GET: api/reports/actors/most-active
    /// <summary>
    /// De fem skådespelare som är med i flest filmer.
    /// </summary>
    /// <response code="200">Topp 5 skådespelare.</response>
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
        => Ok(await serviceManager.ReportService.GetMostActiveActorsAsync());

    // GET: api/reports/movies/average-ratings
    /// <summary>
    /// Snittbetyget för varje genre, högst först.
    /// </summary>
    /// <remarks>
    /// Genrer utan recensioner får snittbetyget 0.
    /// </remarks>
    /// <response code="200">Snittbetyg per genre.</response>
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingsDto>>> GetAverageRatingGenre()
        => Ok(await serviceManager.ReportService.GetAverageRatingPerGenreAsync());

    // GET: api/reports/movies/top5pergenre
    /// <summary>
    /// De fem filmerna med högst snittbetyg i varje genre.
    /// </summary>
    /// <response code="200">Topp 5 filmer per genre.</response>
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreTopMoviesDto>>> GetTop5PerGenre()
        => Ok(await serviceManager.ReportService.GetTop5PerGenreAsync());
}
