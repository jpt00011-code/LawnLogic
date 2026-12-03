namespace LawnLogic.Models;
public class DashboardViewModel
{
    public int CustomerCount { get; set; }
    public int UpcomingCount { get; set; }
    public int CompletedCount { get; set; }
    public decimal PipelineValue { get; set; }
    public List<LandscapingJob> UpcomingJobs { get; set; } = new();
}
