using BasicWeatherApp.Models;

namespace BasicWeatherApp.Services;

public interface IWeatherService
{

    Task<SpecificResults> GetWeather(String location);
}