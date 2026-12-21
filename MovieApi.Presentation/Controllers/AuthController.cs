using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs.Auth;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;

namespace MovieApi.Presentation.Controllers;

/// <summary>
/// Registrering och inloggning. Lämnar ut en JWT som används mot skyddade endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string DefaultRole = "User";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ITokenService _tokenService;

    /// <summary>
    /// Tar emot Identitys hanterare för användare och roller, samt tjänsten som skapar token.
    /// </summary>
    public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
    }

    /// <summary>
    /// Skapar ett nytt konto. Nya konton får rollen User.
    /// </summary>
    /// <param name="dto">E-post, lösenord och valfritt namn.</param>
    /// <response code="201">Kontot skapades.</response>
    /// <response code="400">Ogiltiga uppgifter, t.ex. för svagt lösenord eller upptagen e-post.</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        // Bygg användaren. E-posten används även som användarnamn.
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName
        };

        // Identity hashar lösenordet, kollar reglerna och sparar i AspNetUsers
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            // Lägg Identitys felmeddelanden i ModelState så att svaret blir en vanlig ProblemDetails
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.Code, error.Description);

            return ValidationProblem(ModelState);
        }

        // Skapa rollen om den saknas. Seedningen gör det i Development, men inte i produktion.
        if (!await _roleManager.RoleExistsAsync(DefaultRole))
            await _roleManager.CreateAsync(new ApplicationRole(DefaultRole));

        // Koppla användaren till rollen (en rad i AspNetUserRoles)
        await _userManager.AddToRoleAsync(user, DefaultRole);

        return StatusCode(StatusCodes.Status201Created, new { Message = "Kontot skapades." });
    }

    /// <summary>
    /// Loggar in och returnerar en JWT som gäller i 30 minuter.
    /// </summary>
    /// <param name="dto">E-post och lösenord.</param>
    /// <response code="200">Inloggningen lyckades, token finns i svaret.</response>
    /// <response code="401">Fel e-post eller lösenord.</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // Leta upp användaren via e-post
        var user = await _userManager.FindByEmailAsync(dto.Email);

        // Samma svar oavsett om e-posten saknas eller lösenordet är fel,
        // så att ingen kan lista ut vilka e-postadresser som har konton
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("Ogiltiga användaruppgifter.");

        // Hämta rollerna och låt TokenService tillverka passet
        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenService.CreateToken(user, roles);

        return Ok(new { Token = token });
    }
}