namespace BasicWeatherApp.Models;

public class SpecificResults
{
    public Main main { get; set; } 
    public string name { get; set; }
    
    public class Main
    {
        public double temp { get; set; }
        public float tempInCelsius => (float)(temp - 273.15); 
        public double feels_like { get; set; }
        
        public float feelsInCelsius => (float)(feels_like - 273.15); 
        public double Humidity { get; set; }
    }
    
}