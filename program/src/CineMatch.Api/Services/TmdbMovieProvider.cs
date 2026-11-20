namespace CineMatch.Api.Services
{
  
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

        public async Task<string> GetPopularMoviesAsync()
        {
            var apiKey =
                _configuration["Tmdb:ApiKey"];
            Console.WriteLine(_configuration["Tmdb:ApiKey"]);

            var url =
                $"https://api.themoviedb.org/3/movie/popular?api_key={apiKey}&language=de-DE";

            return await _httpClient.GetStringAsync(url);
        }
    }
}
