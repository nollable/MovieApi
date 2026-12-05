using MovieApi.Core.DTOs.Shared;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

[Route("api")]
[ApiController]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies/5/reviews?page=1&pageSize=10
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(int movieId, [FromQuery] PagingParameters paging)
    {
        if (!await serviceManager.MovieService.ExistsAsync(movieId))
            return NotFound();

        return Ok(await serviceManager.ReviewService.GetReviewsAsync(movieId, paging));
    }

    // POST: api/movies/5/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        if (!await serviceManager.MovieService.ExistsAsync(movieId))
            return NotFound();

        var review = await serviceManager.ReviewService.CreateAsync(movieId, dto);
        return CreatedAtAction(nameof(GetReviews), new { movieId }, review);
    }

    // DELETE: api/reviews/7
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var deleted = await serviceManager.ReviewService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
