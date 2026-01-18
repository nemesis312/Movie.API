# Movie.API

A .NET Aspire-based REST API for searching movies using the [OMDb API](https://www.omdbapi.com/).

## Features

- Search movies by title via OMDb API integration
- In-memory caching to reduce external API calls
- Built with .NET Aspire for cloud-native development
- Swagger/OpenAPI documentation

## Project Structure

```
Movie.API/
├── Movie.API/                    # Main API project
│   ├── Controllers/              # API endpoints
│   ├── Models/                   # DTOs and data models
│   └── Services/                 # Business logic and external API integration
├── Movie.API.AppHost/            # .NET Aspire orchestrator
└── Movie.API.ServiceDefaults/    # Shared service configuration
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [OMDb API Key](https://www.omdbapi.com/apikey.aspx) (free tier available)

## Getting Started

### 1. Clone the repository

```bash
git clone git@github.com:nemesis312/Movie.API.git
cd Movie.API
```

### 2. Configure the API Key

Copy the example configuration file and add your OMDb API key:

```bash
cp Movie.API/appsettings.Development.json.example Movie.API/appsettings.Development.json
```

Edit `Movie.API/appsettings.Development.json` and replace `YOUR_API_KEY_HERE` with your actual API key:

```json
{
  "Omdb": {
    "BaseUrl": "https://www.omdbapi.com/",
    "ApiKey": "your_actual_api_key"
  }
}
```

### 3. Run the application

Using .NET Aspire (recommended):

```bash
dotnet run --project Movie.API.AppHost
```

Or run the API directly:

```bash
dotnet run --project Movie.API
```

### 4. Access the API

- Swagger UI: `https://localhost:<port>/swagger`
- API endpoint: `GET /api/movies/search?title=<movie_title>`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/movies/search?title={title}` | Search movies by title |

### Example Request

```bash
curl "https://localhost:5001/api/movies/search?title=batman"
```

## Configuration

The application uses the standard .NET configuration system. Sensitive values should be stored in:

- `appsettings.Development.json` (local development - **not committed to git**)
- Environment variables (production)
- User secrets (alternative for development)

## License

This project is for educational purposes.
