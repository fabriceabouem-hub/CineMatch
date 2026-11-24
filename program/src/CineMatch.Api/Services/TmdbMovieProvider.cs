using System.Text.Json;
using CineMatch.Api.Models;
using CineMatch.Api.DTOs;

namespace CineMatch.Api.Services;

public class TmdbMovieProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public TmdbMovieProvider(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<List<MovieDto>> GetPopularMoviesAsync()
    {
        var apiKey = _configuration["Tmdb:ApiKey"];

        var url =
            $"https://api.themoviedb.org/3/movie/popular?api_key={apiKey}&language=de-DE";

        var json =
            await _httpClient.GetStringAsync(url);

        var response =
    JsonSerializer.Deserialize<TmdbResponse>(
        json,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return response!.Results
            .Select(movie => new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl =
                    $"https://image.tmdb.org/t/p/w500{movie.PosterPath}",
                ReleaseDate = movie.ReleaseDate
            })
            .ToList();
    }
    public async Task<MovieDto?> GetMovieAsync(int id)
    {
        var apiKey = _configuration["Tmdb:ApiKey"];

        var url =
            $"https://api.themoviedb.org/3/movie/{id}?api_key={apiKey}&language=de-DE";

        var json =
            await _httpClient.GetStringAsync(url);

        var movie =
            JsonSerializer.Deserialize<TmdbMovie>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        if (movie == null)
            return null;

        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Overview = movie.Overview,
            PosterUrl =
                $"https://image.tmdb.org/t/p/w500{movie.PosterPath}",
            ReleaseDate = movie.ReleaseDate
        };
    }
    public async Task<List<MovieDto>> SearchMoviesAsync(string query)
    {
        var apiKey = _configuration["Tmdb:ApiKey"];

        var url =
            $"https://api.themoviedb.org/3/search/movie?api_key={apiKey}&query={query}&language=de-DE";

        var json = await _httpClient.GetStringAsync(url);

        var response = JsonSerializer.Deserialize<TmdbResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return response!.Results
            .Select(movie => new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl =
                    $"https://image.tmdb.org/t/p/w500{movie.PosterPath}",
                ReleaseDate = movie.ReleaseDate
            })
            .ToList();
    }
    public async Task<List<MovieDto>> GetTopRatedMoviesAsync()
    {
        var apiKey = _configuration["Tmdb:ApiKey"];

        var url =
            $"https://api.themoviedb.org/3/movie/top_rated?api_key={apiKey}&language=de-DE";

        var json = await _httpClient.GetStringAsync(url);

        var response = JsonSerializer.Deserialize<TmdbResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return response!.Results
            .Select(movie => new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl =
                    $"https://image.tmdb.org/t/p/w500{movie.PosterPath}",
                ReleaseDate = movie.ReleaseDate
            })
            .ToList();
    }
}