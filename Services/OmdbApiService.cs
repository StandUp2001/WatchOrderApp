using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WatchOrderApp.Models;

namespace WatchOrderApp.Services;

public class OmdbApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string ApiUrl = "http://www.omdbapi.com/";

    public OmdbApiService()
    {
        // Load environment variables from the .env file
        DotNetEnv.Env.Load();

        // Retrieve the OMDB API key from the environment
        _apiKey = Environment.GetEnvironmentVariable("OMDB_API_KEY") ?? throw new InvalidOperationException("OMDB_API_KEY not found in environment variables");

        _httpClient = new HttpClient();
    }

    public async Task<MediaItem?> GetMediaItemFromImdbIdAsync(string imdbId)
    {
        var url = $"{ApiUrl}?i={imdbId}&apikey={_apiKey}";
        var response = await _httpClient.GetStringAsync(url);

        var data = JsonConvert.DeserializeObject<OmdbResponse>(response);

        if (data?.Response == "True")
        {
            return new MediaItem
            {
                Title = data?.Title ?? "Unknown",  // Default value for Title if null
                Type = data?.Type ?? "Unknown",    // Default value for Type if null
                ImagePath = data?.Poster ?? "",    // Default to empty string if Poster is null
                Order = 1,
                ImdbId = imdbId,
            };
        }

        return null;  // Return null if API response indicates error
    }


    private class OmdbResponse
    {
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Poster { get; set; }
        public string? Response { get; set; }
    }
}