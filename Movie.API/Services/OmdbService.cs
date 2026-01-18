using Movie.API.Models;

namespace Movie.API.Services;

public class OmdbService : IOmdbService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public OmdbService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<OmdbSearchResponse?> SearchMoviesAsync(string title)
    {
        var apiKey = _config["Omdb:ApiKey"];
        var response = await _httpClient.GetAsync($"?s={title}&apikey={apiKey}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<OmdbSearchResponse>();
    }
}