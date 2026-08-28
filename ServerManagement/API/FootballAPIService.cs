using System.Text.Json;
using ServerManagement.Models;

namespace ServerManagement.API;

public class FootballAPIService
{
    private readonly HttpClient _httpClient;

    public FootballAPIService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves the available football competitions.
    /// </summary>
    public async Task<APIResponseModel> GetCompetitionsAsync()
    {
        try
        {
            using var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://api.football-data.org/v4/competitions/")
            };

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<APIResponseModel>(responseJson);
            Console.WriteLine("Request from API successfull. Data fetched and deserialised.");
            return data;
        }
        catch (Exception) 
        {
            Console.WriteLine("Error occurred while fetching competitions.");
            return new APIResponseModel();
        }
    }
}
