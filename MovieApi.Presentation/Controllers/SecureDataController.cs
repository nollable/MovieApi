using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Testendpoint som kräver en giltig JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Vakten: utan giltig token blir det 401
public class SecureDataController : ControllerBase
{
    /// <summary>
    /// Hälsar på den inloggade användaren.
    /// </summary>
    /// <response code="200">Token godkänd.</response>
    /// <response code="401">Token saknas, är ogiltig eller har gått ut.</response>
    [HttpGet]
    public IActionResult GetSecureData()
    {
        // User fylldes i av UseAuthentication när tokenen packades upp
        var userName = User.FindFirst(ClaimTypes.Name)?.Value;

        return Ok(new { Message = $"Grattis {userName}, du har nått en skyddad endpoint!" });
    }
}