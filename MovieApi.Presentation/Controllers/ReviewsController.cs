using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.DTOs.Shared;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Läsa, skriva och ta bort recensioner av filmer.
/// </summary>
[Route("api")]
[ApiController]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies/5/reviews?page=1&pageSize=10
    /// <summary>
    /// Hämtar recensionerna för en film, sida för sida.
    /// </summary>
    /// <param name="movieId">Filmens id.</param>
    /// <param name="paging">Sidnummer och antal per sida (standard 10, max 100).</param>
    /// <response code="200">En sida med recensioner.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(int movieId, [FromQuery] PagingParameters paging)
        => Ok(await serviceManager.ReviewService.GetReviewsAsync(movieId, paging));

    // POST: api/movies/5/reviews
    /// <summary>
    /// Lägger till en recension på en film.
    /// </summary>
    /// <remarks>
    /// En film får ha max 10 recensioner. Filmer som är äldre än 20 år får ha max 5.
    /// </remarks>
    /// <param name="movieId">Filmens id.</param>
    /// <param name="dto">Recensionen som ska skapas.</param>
    /// <response code="201">Recensionen skapades.</response>
    /// <response code="400">Något fält är felaktigt.</response>
    /// <response code="404">Ingen film med det id:t.</response>
    /// <response code="422">Filmen har redan max antal recensioner.</response>
    [Authorize]
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        var review = await serviceManager.ReviewService.CreateAsync(movieId, dto);
        return CreatedAtAction(nameof(GetReviews), new { movieId }, review);
    }

    // DELETE: api/reviews/7
    /// <summary>
    /// Tar bort en recension.
    /// </summary>
    /// <param name="id">Recensionens id.</param>
    /// <response code="204">Recensionen togs bort.</response>
    /// <response code="404">Ingen recension med det id:t.</response>
    [Authorize(Roles = "Admin")]
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await serviceManager.ReviewService.DeleteAsync(id);
        return NoContent();
    }
}
