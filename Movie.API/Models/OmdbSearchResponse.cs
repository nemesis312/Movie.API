namespace Movie.API.Models;

public class OmdbSearchResponse
{
    public List<OmdbMovieDto> Search { get; set; }
    public string? TotalResults { get; set; }
    public string? Response { get; set; }
}