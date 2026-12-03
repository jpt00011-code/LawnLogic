using LawnLogic.Data;
using LawnLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LawnLogic.Controllers;
public class JobsController : Controller
{
    private readonly LawnLogicDbContext _db;
    public JobsController(LawnLogicDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, string? status)
    {
        var jobs = _db.Jobs.Include(j => j.Customer).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            jobs = jobs.Where(j => j.ServiceType.Contains(q) ||
                (j.Customer != null && (j.Customer.Name.Contains(q) || j.Customer.City.Contains(q))));
        if (!string.IsNullOrWhiteSpace(status)) jobs = jobs.Where(j => j.Status == status);
        ViewData["Search"] = q;
        ViewData["Status"] = status;
        return View(await jobs.OrderBy(j => j.ScheduledDate).ThenBy(j => j.Id).ToListAsync());
    }

    public async Task<IActionResult> Create(int? customerId)
    {
        await LoadCustomers(customerId);
        return View(new LandscapingJob { CustomerId = customerId ?? 0, ScheduledDate = DateTime.Today.AddDays(1) });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LandscapingJob model)
    {
        await ValidateCustomer(model.CustomerId);
        if (!ModelState.IsValid) { await LoadCustomers(model.CustomerId); return View(model); }
        _db.Jobs.Add(model);
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Job scheduled.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(int id)
    {
        var job = await _db.Jobs.Include(j => j.Customer).FirstOrDefaultAsync(j => j.Id == id);
        return job is null ? NotFound() : View(job);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var job = await _db.Jobs.FindAsync(id);
        if (job is null) return NotFound();
        await LoadCustomers(job.CustomerId);
        return View(job);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LandscapingJob model)
    {
        if (id != model.Id) return BadRequest();
        await ValidateCustomer(model.CustomerId);
        if (!ModelState.IsValid) { await LoadCustomers(model.CustomerId); return View(model); }
        var existing = await _db.Jobs.FindAsync(id);
        if (existing is null) return NotFound();
        existing.CustomerId = model.CustomerId;
        existing.ServiceType = model.ServiceType;
        existing.ScheduledDate = model.ScheduledDate;
        existing.Status = model.Status;
        existing.EstimatedPrice = model.EstimatedPrice;
        existing.Notes = model.Notes;
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Job updated.";
        return RedirectToAction(nameof(Details), new { id });
    }
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _db.Jobs.Include(j => j.Customer).FirstOrDefaultAsync(j => j.Id == id);
        return job is null ? NotFound() : View(job);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var job = await _db.Jobs.FindAsync(id);
        if (job is null) return NotFound();
        _db.Jobs.Remove(job);
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Job deleted.";
        return RedirectToAction(nameof(Index));
    }
    private async Task LoadCustomers(int? selected = null)
    {
        ViewBag.Customers = new SelectList(await _db.Customers.OrderBy(c => c.Name).ToListAsync(),
            nameof(Customer.Id), nameof(Customer.Name), selected);
    }
    private async Task ValidateCustomer(int id)
    {
        if (!await _db.Customers.AnyAsync(c => c.Id == id))
            ModelState.AddModelError(nameof(LandscapingJob.CustomerId), "Select a valid customer.");
    }
}
