using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models;

public class UrlMapping
{
    public long Id { get; set; }

    [Required]
    public string OriginalUrl { get; set; } = string.Empty;

    [Required]
    public string ShortUrl { get; set; } = string.Empty;

    public int ClickCount { get; set; }

    public DateTime CreatedDate { get; set; }

    public long UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<ClickEvent> ClickEvents { get; set; } = new List<ClickEvent>();
}
