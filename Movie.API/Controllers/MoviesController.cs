using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Movie.API.Services;

namespace Movie.API.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IOmdbService _omdbService;
    private readonly IMemoryCache _cache;

    private sealed record CacheEntry(bool Found, object? Payload);

    public MoviesController(IOmdbService omdbService, IMemoryCache cache)
    {
        _omdbService = omdbService;
        _cache = cache;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest("Title is required");

        var normalizedTitle = title.Trim().ToLowerInvariant();
        var cacheKey = $"omdb:search:{normalizedTitle}";

        if (_cache.TryGetValue(cacheKey, out CacheEntry? cached) && cached is not null)
        {
            if (!cached.Found)
                return NotFound();

            return Ok(cached.Payload);
        }

        var result = await _omdbService.SearchMoviesAsync(title);

        // Cache the outcome. Cache negative results briefly to reduce repeated external calls.
        if (result == null || result.Response == "False")
        {
            _cache.Set(cacheKey, new CacheEntry(false, null), new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
            });

            return NotFound();
        }

        _cache.Set(cacheKey, new CacheEntry(true, result), new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        });

        return Ok(result);
    }
}