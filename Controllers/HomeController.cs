using LawnLogic.Data;
using LawnLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LawnLogic.Controllers;
public class HomeController : Controller
{
    private readonly LawnLogicDbContext _db;
    public HomeController(LawnLogicDbContext db) => _db = db;
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var jobs = _db.Jobs.Include(j => j.Customer);
        var vm = new DashboardViewModel
        {
            CustomerCount = await _db.Customers.CountAsync(),
            UpcomingCount = await jobs.CountAsync(j => j.ScheduledDate >= today && j.Status != "Completed" && j.Status != "Cancelled"),
            CompletedCount = await jobs.CountAsync(j => j.Status == "Completed"),
            PipelineValue = (await jobs.Where(j => j.Status != "Cancelled" && j.Status != "Completed")
                .Select(j => j.EstimatedPrice).ToListAsync()).Sum(),
            UpcomingJobs = await jobs.Where(j => j.ScheduledDate >= today && j.Status != "Completed" && j.Status != "Cancelled")
                .OrderBy(j => j.ScheduledDate).Take(6).ToListAsync()
        };
        return View(vm);
    }
    public IActionResult Error() => View();
}
