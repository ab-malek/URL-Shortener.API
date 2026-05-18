namespace UrlShortener.Api.Dtos;

public class JwtAuthenticationResponse
{
    public JwtAuthenticationResponse(string token)
    {
        Token = token;
    }

    public string Token { get; }
}
