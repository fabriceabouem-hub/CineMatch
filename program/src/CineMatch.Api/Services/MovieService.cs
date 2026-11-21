using CineMatch.Api.DTOs;

namespace CineMatch.Api.Services;

public class MovieService
{
    private readonly TmdbMovieProvider _provider;

    public MovieService(TmdbMovieProvider provider)
    {
        _provider = provider;
    }

    public async Task<MovieDto?> GetNextMovieAsync()
    {
        var movies =
            await _provider.GetPopularMoviesAsync();

        return movies.FirstOrDefault();
    }
}
