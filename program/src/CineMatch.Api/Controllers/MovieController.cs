using CineMatch.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
    private readonly TmdbMovieProvider _provider;

    public MovieController(
        TmdbMovieProvider provider)
    {
        _provider = provider;
    }

    [HttpGet("popular")]
    public async Task<IActionResult> Popular()
    {
        var movies =
            await _provider.GetPopularMoviesAsync();

        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id)
    {
        var movie = await _provider.GetMovieAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search(
    [FromQuery] string query)
    {
        var movies = await _provider.SearchMoviesAsync(query);

        return Ok(movies);
    }
    [HttpGet("top-rated")]
    public async Task<IActionResult> TopRated()
    {
        return Ok(
            await _provider.GetTopRatedMoviesAsync());
    }
}