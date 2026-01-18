using Movie.API.Models;

namespace Movie.API.Services;

public interface IOmdbService
{
    Task<OmdbSearchResponse?> SearchMoviesAsync(string title);
}