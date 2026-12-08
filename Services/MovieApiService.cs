using System.Net;
using System.Net.Http.Json;
using BlazorWebAppMovieAPI.Models;

namespace BlazorWebAppMovieAPI.Services
{                                                                           
    public class MovieApiService
    {
        private readonly IHttpClientFactory _clientFactory;

        public MovieApiService(IHttpClientFactory httpClientFactory)
        {
            _clientFactory = httpClientFactory;
        }

        // Skapar en HttpClient med den konfiguration vi angav i Program.cs.
        private HttpClient CreateClient() =>
            _clientFactory.CreateClient("MovieApi");

        // Hämtar alla filmer: GET /api/movies
        public async Task<List<MovieDto>> GetMoviesAsync()
        {
            //var client = CreateClient();

            //// GetFromJsonAsync hämtar JSON och konverterar den automatiskt till List<MovieDto>.
            //return await _clientFactory.GetFromJsonAsync<List<MovieDto>>("api/movies")
            //    ?? new List<MovieDto>();

            using var client = _clientFactory.CreateClient("MovieApi"); // Eller _clientFactory.CreateClient()

            return await client.GetFromJsonAsync<List<MovieDto>>("api/movies")
                ?? [];
        }

        // Hämtar en enskild film: GET /api/movies/{id}
        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            var client = CreateClient();

            // Om API:t svarar 404 returneras null i stället för att kasta ett undantag.
            return await client.GetFromJsonAsync<MovieDto?>($"api/movies/{id}");
        }

        // Skapar en film: POST /api/movies
        public async Task<MovieDto?> CreateMovieAsync(CreateMovieDto newMovie)
        {
            var client = CreateClient();

            // PostAsJsonAsync serialiserar objektet till JSON och skickar POST-anropet.
            var response = await client.PostAsJsonAsync("api/movies", newMovie);

            if (response.IsSuccessStatusCode)
            {
                // API:t returnerar den skapade filmen, inklusive det nya Id:t.
                return await response.Content.ReadFromJsonAsync<MovieDto>();
            }

            // Här kan du logga, visa ett fel eller kasta ett eget undantag.
            return null;
        }
    }
}
