using System.Text.Json.Serialization;

namespace CineMatch.Api.Models;

public class TmdbResponse
{
    [JsonPropertyName("results")]
    public List<TmdbMovie> Results { get; set; } = new();
}
