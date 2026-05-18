using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    private readonly UrlMappingService _urlMappingService;

    public RedirectController(UrlMappingService urlMappingService)
    {
        _urlMappingService = urlMappingService;
    }

    [HttpGet("{shortUrl}")]
    public async Task<IActionResult> RedirectToOriginal([FromRoute] string shortUrl)
    {
        var urlMapping = await _urlMappingService.GetOriginalUrlAsync(shortUrl);
        if (urlMapping is null)
        {
            return NotFound();
        }

        return Redirect(urlMapping.OriginalUrl);
    }
}
