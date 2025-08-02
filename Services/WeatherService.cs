using System.Text.Json;
using BasicWeatherApp.Models;

namespace BasicWeatherApp.Services;

public class WeatherService: IWeatherService
{
    private static readonly HttpClient client = new HttpClient();
    private const string apiKey = "f03acb29c3d88284cdf038f146130878";
    
    public async Task<SpecificResults> GetWeather(string location)
    {
        string url = $"http://api.openweathermap.org/data/2.5/weather?q={location}&APPID={apiKey}";
        
        HttpResponseMessage response = client.GetAsync(url).Result;
        
        var responsebody = response.Content.ReadAsStringAsync().Result;
        
        var res = JsonSerializer.Deserialize<SpecificResults>(responsebody);
        
        return res;
    }
}