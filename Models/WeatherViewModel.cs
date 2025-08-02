namespace BasicWeatherApp.Models;

public class WeatherViewModel
{
    public SpecificResults SpecificResults { get; set; }
    public string Location { get; set; } = "Manila"; // Default location
}