using CineMatch.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch.Api.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupMovieController : ControllerBase
{
    private readonly MovieService _movieService;

    public GroupMovieController(
        MovieService movieService)
    {
        _movieService = movieService;
    }

    [HttpGet("{id}/next-movie")]
    public async Task<IActionResult> GetNextMovie(
        int id)
    {
        var movie =
            await _movieService.GetNextMovieAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }
}
