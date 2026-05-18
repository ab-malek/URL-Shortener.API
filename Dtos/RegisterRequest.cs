namespace UrlShortener.Api.Dtos;

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public IEnumerable<string>? Roles { get; set; }
    public string Password { get; set; } = string.Empty;
}
