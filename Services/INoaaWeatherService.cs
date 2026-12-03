using LawnLogic.Models;
namespace LawnLogic.Services;
public interface INoaaWeatherService
{
    Task<WeatherReport> GetForecastAsync(double latitude, double longitude, string locationName);
}
