using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;

    public AuthController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost("public/login")]
    public async Task<IActionResult> LoginUser([FromBody] LoginRequest loginRequest)
    {
        try
        {
            var response = await _userService.AuthenticateUserAsync(loginRequest);
            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized("Invalid username or password.");
        }
    }

    [HttpPost("public/register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterRequest registerRequest)
    {
        var existing = await _userService.FindByUsernameAsync(registerRequest.Username);
        if (existing is not null)
        {
            return Conflict("Username already exists.");
        }

        await _userService.RegisterUserAsync(registerRequest);
        return Ok("User registered successfully");
    }
}
