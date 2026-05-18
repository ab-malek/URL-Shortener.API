using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.Services;

public class UrlMappingService
{
    private readonly AppDbContext _dbContext;
    private readonly Random _random = new();

    public UrlMappingService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UrlMappingDto> CreateShortUrlAsync(string originalUrl, User user)
    {
        string shortUrl;
        do
        {
            shortUrl = GenerateShortUrl();
        } while (await _dbContext.UrlMappings.AnyAsync(mapping => mapping.ShortUrl == shortUrl));

        var urlMapping = new UrlMapping
        {
            OriginalUrl = originalUrl,
            ShortUrl = shortUrl,
            UserId = user.Id,
            CreatedDate = DateTime.UtcNow
        };

        _dbContext.UrlMappings.Add(urlMapping);
        await _dbContext.SaveChangesAsync();

        await _dbContext.Entry(urlMapping).Reference(mapping => mapping.User).LoadAsync();
        return ToDto(urlMapping);
    }

    public async Task<List<UrlMappingDto>> GetUrlsByUserAsync(User user)
    {
        return await _dbContext.UrlMappings
            .Where(mapping => mapping.UserId == user.Id)
            .Include(mapping => mapping.User)
            .OrderByDescending(mapping => mapping.CreatedDate)
            .Select(mapping => ToDto(mapping))
            .ToListAsync();
    }

    public async Task<List<ClickEventDto>?> GetClickEventByDateAsync(string shortUrl, DateTime start, DateTime end)
    {
        var urlMapping = await _dbContext.UrlMappings
            .FirstOrDefaultAsync(mapping => mapping.ShortUrl == shortUrl);

        if (urlMapping is null)
        {
            return null;
        }

        return await _dbContext.ClickEvents
            .Where(click => click.UrlMappingId == urlMapping.Id && click.ClickDate >= start && click.ClickDate <= end)
            .GroupBy(click => click.ClickDate.Date)
            .Select(group => new ClickEventDto
            {
                ClickDate = group.Key,
                Count = group.LongCount()
            })
            .ToListAsync();
    }

    public async Task<Dictionary<DateTime, long>> GetTotalClickByUserAndDateAsync(User user, DateTime start, DateTime end)
    {
        var urlMappingIds = await _dbContext.UrlMappings
            .Where(mapping => mapping.UserId == user.Id)
            .Select(mapping => mapping.Id)
            .ToListAsync();

        var events = await _dbContext.ClickEvents
            .Where(click => urlMappingIds.Contains(click.UrlMappingId)
                && click.ClickDate >= start.Date
                && click.ClickDate < end.Date.AddDays(1))
            .ToListAsync();

        return events
            .GroupBy(click => click.ClickDate.Date)
            .ToDictionary(group => group.Key, group => group.LongCount());
    }

    public async Task<UrlMapping?> GetOriginalUrlAsync(string shortUrl)
    {
        var urlMapping = await _dbContext.UrlMappings
            .FirstOrDefaultAsync(mapping => mapping.ShortUrl == shortUrl);

        if (urlMapping is null)
        {
            return null;
        }

        urlMapping.ClickCount += 1;

        var clickEvent = new ClickEvent
        {
            UrlMappingId = urlMapping.Id,
            ClickDate = DateTime.UtcNow
        };

        _dbContext.ClickEvents.Add(clickEvent);
        await _dbContext.SaveChangesAsync();

        return urlMapping;
    }

    private UrlMappingDto ToDto(UrlMapping mapping)
    {
        return new UrlMappingDto
        {
            Id = mapping.Id,
            OriginalUrl = mapping.OriginalUrl,
            ShortUrl = mapping.ShortUrl,
            ClickCount = mapping.ClickCount,
            CreatedAt = mapping.CreatedDate,
            Username = mapping.User.Username
        };
    }

    private string GenerateShortUrl()
    {
        const string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var buffer = new char[8];

        for (var i = 0; i < buffer.Length; i++)
        {
            buffer[i] = characters[_random.Next(characters.Length)];
        }

        return new string(buffer);
    }
}
