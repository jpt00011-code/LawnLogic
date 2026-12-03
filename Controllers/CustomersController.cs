using LawnLogic.Data;
using LawnLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LawnLogic.Controllers;
public class CustomersController : Controller
{
    private readonly LawnLogicDbContext _db;
    public CustomersController(LawnLogicDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var customers = _db.Customers.Include(c => c.Jobs).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            customers = customers.Where(c => c.Name.Contains(q) || c.City.Contains(q) ||
                (c.Email != null && c.Email.Contains(q)) || (c.Phone != null && c.Phone.Contains(q)));
        ViewData["Search"] = q;
        return View(await customers.OrderBy(c => c.Name).ToListAsync());
    }
    public IActionResult Create() => View(new Customer());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer model)
    {
        ValidateLocation(model);
        if (!ModelState.IsValid) return View(model);
        _db.Customers.Add(model);
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Customer created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await _db.Customers.Include(c => c.Jobs).FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _db.Customers.FindAsync(id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Customer model)
    {
        if (id != model.Id) return BadRequest();
        ValidateLocation(model);
        if (!ModelState.IsValid) return View(model);
        var existing = await _db.Customers.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Name = model.Name;
        existing.Email = model.Email;
        existing.Phone = model.Phone;
        existing.StreetAddress = model.StreetAddress;
        existing.City = model.City;
        existing.State = model.State;
        existing.Latitude = model.Latitude;
        existing.Longitude = model.Longitude;
        existing.Notes = model.Notes;
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Customer updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _db.Customers.Include(c => c.Jobs).FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await _db.Customers.Include(c => c.Jobs).FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return NotFound();
        if (customer.Jobs.Count > 0)
        {
            ModelState.AddModelError("", "Delete this customer's jobs first to preserve the job history.");
            return View("Delete", customer);
        }
        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
        TempData["Notice"] = "Customer deleted.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateLocation(Customer c)
    {
        if (c.Latitude.HasValue != c.Longitude.HasValue)
            ModelState.AddModelError("", "Enter both latitude and longitude, or leave both blank.");
        if (c.State is not null && c.State.Length != 2)
            ModelState.AddModelError(nameof(Customer.State), "Use a two-letter U.S. state abbreviation.");
    }
}
