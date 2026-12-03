using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using LawnLogic.Models;
using Microsoft.Extensions.Caching.Memory;

namespace LawnLogic.Services;

public class NoaaWeatherService : INoaaWeatherService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<NoaaWeatherService> _logger;

    public NoaaWeatherService(HttpClient http, IMemoryCache cache, ILogger<NoaaWeatherService> logger)
    {
        _http = http;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherReport> GetForecastAsync(double latitude, double longitude, string locationName)
    {
        var key = $"weather:{latitude:F4}:{longitude:F4}";
        if (_cache.TryGetValue(key, out WeatherReport? cached) && cached is not null)
            return CopyForLocation(cached, locationName);

        var report = new WeatherReport { Latitude = latitude, Longitude = longitude, LocationName = locationName };
        if (latitude is < -90 or > 90 || longitude is < -180 or > 180 || !double.IsFinite(latitude) || !double.IsFinite(longitude))
        {
            report.Error = "Please enter valid latitude and longitude coordinates.";
            return report;
        }

        try
        {
            var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
            var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
            using var pointDoc = JsonDocument.Parse(await _http.GetStringAsync($"https://api.weather.gov/points/{lat},{lon}"));
            var forecastUrl = pointDoc.RootElement.GetProperty("properties").GetProperty("forecast").GetString();
            // Only permit NOAA's own HTTPS URL returned from its /points endpoint.
            if (!Uri.TryCreate(forecastUrl, UriKind.Absolute, out var url) ||
                url.Scheme != Uri.UriSchemeHttps || url.Host != "api.weather.gov")
                throw new InvalidDataException("Unexpected NOAA forecast URL.");

            using var forecastDoc = JsonDocument.Parse(await _http.GetStringAsync(url));
            var periods = forecastDoc.RootElement.GetProperty("properties").GetProperty("periods");
            foreach (var p in periods.EnumerateArray().Take(14))
            {
                var f = new ForecastPeriod
                {
                    Name = ReadText(p, "name"),
                    ShortForecast = ReadText(p, "shortForecast"),
                    Wind = ReadText(p, "windSpeed"),
                    IsDaytime = p.TryGetProperty("isDaytime", out var day) && day.ValueKind == JsonValueKind.True,
                    TemperatureF = ReadInt(p, "temperature"),
                    RainChance = p.TryGetProperty("probabilityOfPrecipitation", out var prob) ? ReadInt(prob, "value") : null
                };
                if (DateTimeOffset.TryParse(ReadText(p, "startTime"), out var time)) f.StartTime = time;
                (f.Risk, f.SchedulingAdvice) = Assess(f);
                report.Periods.Add(f);
            }

            // Alerts enhance decision-making, but forecast remains usable if alerts endpoint fails.
            try
            {
                using var alertsDoc = JsonDocument.Parse(await _http.GetStringAsync($"https://api.weather.gov/alerts/active?point={lat},{lon}"));
                if (alertsDoc.RootElement.TryGetProperty("features", out var features))
                {
                    foreach (var a in features.EnumerateArray().Take(5))
                    {
                        var props = a.GetProperty("properties");
                        report.Alerts.Add(new WeatherAlert
                        {
                            Event = ReadText(props, "event"),
                            Headline = ReadText(props, "headline"),
                            Severity = ReadText(props, "severity")
                        });
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogWarning(ex, "NOAA alerts unavailable for selected point");
            }
            report.ServiceOpportunities = SuggestServices(report);
            _cache.Set(key, report, TimeSpan.FromMinutes(15));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidDataException)
        {
            _logger.LogWarning(ex, "NOAA weather request failed");
            report.Error = "NOAA weather could not be loaded right now. Check internet access and the location, then try again.";
        }
        return report;
    }

    private static WeatherReport CopyForLocation(WeatherReport original, string locationName) =>
        new() { LocationName = locationName, Latitude = original.Latitude, Longitude = original.Longitude,
            RetrievedAt = original.RetrievedAt, Error = original.Error,
            Periods = original.Periods, Alerts = original.Alerts, ServiceOpportunities = original.ServiceOpportunities };

    private static string ReadText(JsonElement obj, string property) =>
        obj.TryGetProperty(property, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static int? ReadInt(JsonElement obj, string property) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(property, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : null;

    public static (string risk, string advice) Assess(ForecastPeriod p)
    {
        var text = p.ShortForecast.ToLowerInvariant();
        var windMax = Regex.Matches(p.Wind, @"\d+").Select(m => int.TryParse(m.Value, out var v) ? v : 0).DefaultIfEmpty(0).Max();
        if (text.Contains("thunder") || text.Contains("tornado") || text.Contains("hail") || windMax >= 25)
            return ("High", "Avoid outdoor work during storms or strong winds; reassess before dispatch.");
        if (text.Contains("snow") || text.Contains("ice") || (p.RainChance.HasValue && p.RainChance.Value >= 60))
            return ("High", "Consider moving mowing or application jobs to a drier day.");
        if ((p.RainChance.HasValue && p.RainChance.Value >= 35) || (p.TemperatureF.HasValue && p.TemperatureF.Value >= 95) || windMax >= 18)
            return ("Caution", "Review timing and conditions; consider an early start or backup date.");
        return ("Good", "Potentially suitable for outdoor jobs; verify local conditions before work.");
    }

    private static List<string> SuggestServices(WeatherReport r)
    {
        var next = r.Periods.Where(p => p.StartTime >= DateTimeOffset.Now.AddHours(-12)).Take(8).ToList();
        if (next.Count == 0) next = r.Periods.Take(8).ToList();
        var suggestions = new List<string>();
        if (next.Any(p => p.RainChance >= 60 || p.ShortForecast.Contains("rain", StringComparison.OrdinalIgnoreCase)))
            suggestions.Add("Offer drainage checks or gutter cleanups after the rain has passed.");
        if (next.Any(p => p.TemperatureF >= 90))
            suggestions.Add("Promote irrigation inspections and water-efficient lawn consultations.");
        if (next.Any(p => p.Risk == "Good"))
            suggestions.Add("Offer mowing, edging, or mulching appointments during forecast-favorable periods.");
        if (r.Alerts.Count > 0)
            suggestions.Add("Notify customers about schedule changes during active weather alerts.");
        if (suggestions.Count == 0)
            suggestions.Add("Review the forecast and offer seasonal lawn assessments when conditions permit.");
        return suggestions;
    }
}
