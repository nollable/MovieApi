using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Inloggning. Lämnar ut en JWT som används mot skyddade endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Tar emot konfigurationen så att vi kan läsa JwtSettings från appsettings.json.
    /// </summary>
    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Loggar in och returnerar en JWT som gäller i 30 minuter.
    /// </summary>
    /// <param name="model">Användarnamn och lösenord.</param>
    /// <response code="200">Inloggningen lyckades, token finns i svaret.</response>
    /// <response code="401">Fel användarnamn eller lösenord.</response>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel model)
    {
        // Hårdkodad kontroll tills vi kopplar in Identity
        if (model.Username != "admin" || model.Password != "hemligt")
            return Unauthorized("Ogiltiga användaruppgifter.");

        // Claims: informationen vi bakar in i passet
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, model.Username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        // Stämpeln: samma Secret som vakten i Program.cs använder för att kontrollera
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Själva passet
        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds
        );

        // WriteToken gör om passet till strängen xxxxx.yyyyy.zzzzz
        return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}

/// <summary>
/// Det klienten skickar in vid inloggning.
/// </summary>
public class LoginModel
{
    /// <summary>Användarnamn.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Lösenord.</summary>
    public string Password { get; set; } = string.Empty;
}