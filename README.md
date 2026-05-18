# URL Shortener API (ASP.NET Core)

ASP.NET Core Web API for a URL shortener with JWT authentication, user-specific URLs, redirects, and click analytics. The backend uses PostgreSQL via Entity Framework Core.

## Features
- JWT auth with username/password
- Short URL generation with uniqueness checks
- Redirect short URL to original URL
- Click tracking and analytics by date range
- Per-user URL listing

## Tech Stack
- ASP.NET Core (net8.0)
- Entity Framework Core
- PostgreSQL (Npgsql)
- JWT Bearer authentication

## Configuration
Edit [appsettings.json](appsettings.json) and set:
- ConnectionStrings:Default
- Jwt:Secret (Base64 string)
- Jwt:ExpirationMs

Example connection string:
Host=localhost;Database=urlshortenerdb;Username=postgres;Password=password;

## Run Locally
1) Restore packages
   dotnet restore
2) Apply migrations
   dotnet ef database update
3) Run the API
   dotnet run

Base URL: http://localhost:5000 (or https://localhost:5001)

## Authentication
Use the Authorization header after login:
Authorization: Bearer <token>

## API Endpoints
### Auth
- POST /api/auth/public/register
  Body: { "username": "john", "email": "john@example.com", "password": "pass" }
- POST /api/auth/public/login
  Body: { "username": "john", "password": "pass" }
  Response: { "token": "<jwt>" }

### URL Shortening
- POST /api/urls/shorten (auth required)
  Body: { "originalUrl": "https://example.com" }
  Response: { "shortUrl": "abc123", "originalUrl": "https://example.com" }
- GET /api/urls/myurls (auth required)
  Response: list of URLs created by the user

### Redirect
- GET /{shortUrl}
  Redirects to the original URL

### Analytics
- GET /api/urls/analytics/{shortUrl}?startDate=2024-12-01T00:00:00&endDate=2024-12-07T23:59:59 (auth required)
  Response: list of daily click counts
- GET /api/urls/totalClics?startDate=2024-12-01&endDate=2024-12-07 (auth required)
  Response: map of date to total clicks
"# URL-Shortener.API" 
