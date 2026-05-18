namespace UrlShortener.Api.Models;

public class ClickEvent
{
    public long Id { get; set; }

    public DateTime ClickDate { get; set; }

    public long UrlMappingId { get; set; }

    public UrlMapping UrlMapping { get; set; } = null!;
}
