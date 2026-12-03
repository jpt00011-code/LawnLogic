namespace LawnLogic.Models;

public class ForecastPeriod
{
    public string Name { get; set; } = "";
    public DateTimeOffset StartTime { get; set; }
    public int? TemperatureF { get; set; }
    public int? RainChance { get; set; }
    public string ShortForecast { get; set; } = "";
    public string Wind { get; set; } = "";
    public bool IsDaytime { get; set; }
    public string Risk { get; set; } = "Good";
    public string SchedulingAdvice { get; set; } = "";
}

public class WeatherAlert
{
    public string Event { get; set; } = "";
    public string Headline { get; set; } = "";
    public string Severity { get; set; } = "";
}

public class WeatherReport
{
    public string LocationName { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsAvailable => Periods.Count > 0;
    public string? Error { get; set; }
    public DateTimeOffset RetrievedAt { get; set; } = DateTimeOffset.Now;
    public List<ForecastPeriod> Periods { get; set; } = new();
    public List<WeatherAlert> Alerts { get; set; } = new();
    public List<string> ServiceOpportunities { get; set; } = new();
}
