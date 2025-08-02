using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicWeatherApp.Models;
using BasicWeatherApp.Services;

namespace BasicWeatherApp.Controllers;

public class HomeController : Controller
{
    private readonly IWeatherService _weatherService;
    public HomeController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public async Task<IActionResult> Index(string? location)
    {
        var loc = string.IsNullOrEmpty(location) ? "Manila" : location;
        var weatherNow = await _weatherService.GetWeather(loc);

        WeatherViewModel model = new WeatherViewModel()
        {
            Location = loc,
            SpecificResults = weatherNow
        };

        return View(model);
    }
    
    [HttpPost]
    public async Task <IActionResult> UpdateLocation(string newLocation)
    {
        
        return RedirectToAction("Index", new { Location = newLocation });
    }
























    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}