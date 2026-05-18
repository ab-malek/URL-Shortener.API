using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models;

public class User
{
    public long Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "ROLE_USER";

    public ICollection<UrlMapping> UrlMappings { get; set; } = new List<UrlMapping>();
}
