using LawnLogic.Models;
using LawnLogic.Services;
using Microsoft.AspNetCore.Mvc;

namespace LawnLogic.Controllers;
public class WeatherController : Controller
{
    private readonly INoaaWeatherService _weather;
    public WeatherController(INoaaWeatherService weather) => _weather = weather;
    public async Task<IActionResult> Index(double latitude = 27.2439, double longitude = -80.8298, string location = "Okeechobee, FL")
    {
        var report = await _weather.GetForecastAsync(latitude, longitude, location);
        return View(report);
    }
}
