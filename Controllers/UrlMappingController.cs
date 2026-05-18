using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

[ApiController]
[Route("api/urls")]
public class UrlMappingController : ControllerBase
{
    private readonly UrlMappingService _urlMappingService;
    private readonly UserService _userService;

    public UrlMappingController(UrlMappingService urlMappingService, UserService userService)
    {
        _urlMappingService = urlMappingService;
        _userService = userService;
    }

    [HttpPost("shorten")]
    [Authorize(Roles = "ROLE_USER")]
    public async Task<ActionResult<UrlMappingDto>> CreateShortUrl([FromBody] Dictionary<string, string> request)
    {
        if (!request.TryGetValue("originalUrl", out var originalUrl) || string.IsNullOrWhiteSpace(originalUrl))
        {
            return BadRequest("originalUrl is required.");
        }

        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized();
        }

        var user = await _userService.FindByUsernameAsync(username);
        if (user is null)
        {
            return Unauthorized();
        }

        var dto = await _urlMappingService.CreateShortUrlAsync(originalUrl, user);
        return Ok(dto);
    }

    [HttpGet("myurls")]
    [Authorize(Roles = "ROLE_USER")]
    public async Task<ActionResult<List<UrlMappingDto>>> GetUrlsByUser()
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized();
        }

        var user = await _userService.FindByUsernameAsync(username);
        if (user is null)
        {
            return Unauthorized();
        }

        var urls = await _urlMappingService.GetUrlsByUserAsync(user);
        return Ok(urls);
    }

    [HttpGet("analytics/{shortUrl}")]
    [Authorize(Roles = "ROLE_USER")]
    public async Task<ActionResult<List<ClickEventDto>>> GetUrlAnalytics(
        [FromRoute] string shortUrl,
        [FromQuery] string startDate,
        [FromQuery] string endDate)
    {
        var start = DateTime.Parse(startDate, CultureInfo.InvariantCulture);
        var end = DateTime.Parse(endDate, CultureInfo.InvariantCulture);

        var analytics = await _urlMappingService.GetClickEventByDateAsync(shortUrl, start, end);
        if (analytics is null)
        {
            return NotFound();
        }

        return Ok(analytics);
    }

    [HttpGet("totalClics")]
    [Authorize(Roles = "ROLE_USER")]
    public async Task<ActionResult<Dictionary<DateTime, long>>> GetTotalClickByDate(
        [FromQuery] string startDate,
        [FromQuery] string endDate)
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized();
        }

        var user = await _userService.FindByUsernameAsync(username);
        if (user is null)
        {
            return Unauthorized();
        }

        var start = DateTime.Parse(startDate, CultureInfo.InvariantCulture);
        var end = DateTime.Parse(endDate, CultureInfo.InvariantCulture);

        var totalClicks = await _urlMappingService.GetTotalClickByUserAndDateAsync(user, start, end);
        return Ok(totalClicks);
    }
}
