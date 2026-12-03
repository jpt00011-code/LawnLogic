using LawnLogic.Models;

namespace LawnLogic.Data;

// Additional fictional demo customers and jobs for classroom use.
// Safe to run on every startup: existing customers/jobs are not duplicated.
public static class ExtraDemoData
{
    public static void Seed(LawnLogicDbContext db)
    {
        var customers = new[]
        {
            new Customer { Name = "Avery Brooks", Email = "avery.brooks@example.com", Phone = "202-555-0101", StreetAddress = "101 Demo Pine Lane", City = "Okeechobee", State = "FL", Latitude = 27.2439, Longitude = -80.8298, Notes = "Fictional: weekly lawn service; call before arrival." },
            new Customer { Name = "Jordan Ellis", Email = "jordan.ellis@example.com", Phone = "202-555-0102", StreetAddress = "208 Sample Oak Street", City = "Port St. Lucie", State = "FL", Latitude = 27.2730, Longitude = -80.3582, Notes = "Fictional: interested in mulching and irrigation." },
            new Customer { Name = "Taylor Morgan", Email = "taylor.morgan@example.com", Phone = "202-555-0103", StreetAddress = "315 Practice Palm Drive", City = "Orlando", State = "FL", Latitude = 28.5383, Longitude = -81.3792, Notes = "Fictional: needs front-yard edging." },
            new Customer { Name = "Casey Rivera", Email = "casey.rivera@example.com", Phone = "202-555-0104", StreetAddress = "422 Example Bay Road", City = "Tampa", State = "FL", Latitude = 27.9506, Longitude = -82.4572, Notes = "Fictional: check drainage after heavy rain." },
            new Customer { Name = "Riley Harper", Email = "riley.harper@example.com", Phone = "202-555-0105", StreetAddress = "529 Demo Garden Court", City = "West Palm Beach", State = "FL", Latitude = 26.7153, Longitude = -80.0534, Notes = "Fictional: seasonal gutter cleanup." },
            new Customer { Name = "Samira Patel", Email = "samira.patel@example.com", Phone = "202-555-0106", StreetAddress = "636 Sample Cedar Way", City = "Gainesville", State = "FL", Latitude = 29.6516, Longitude = -82.3248, Notes = "Fictional: seasonal fertilization and leaf cleanup." },
            new Customer { Name = "Cameron Reed", Email = "cameron.reed@example.com", Phone = "202-555-0107", StreetAddress = "743 Practice Lake Avenue", City = "Fort Myers", State = "FL", Latitude = 26.6406, Longitude = -81.8723, Notes = "Fictional: interested in landscape installation." },
            new Customer { Name = "Morgan Blake", Email = "morgan.blake@example.com", Phone = "202-555-0108", StreetAddress = "850 Example Creek Lane", City = "Jacksonville", State = "FL", Latitude = 30.3322, Longitude = -81.6557, Notes = "Fictional: monthly mowing and trimming." }
        };

        foreach (var customer in customers)
        {
            if (!db.Customers.Any(c => c.Email == customer.Email))
                db.Customers.Add(customer);
        }
        db.SaveChanges();

        var jobs = new[]
        {
            new { Email = "avery.brooks@example.com", Service = "Lawn mowing", Date = new DateTime(2026, 12, 4), Status = "Scheduled", Price = 95m, Notes = "Weekly maintenance; check NOAA rain chance." },
            new { Email = "avery.brooks@example.com", Service = "Edging & trimming", Date = new DateTime(2026, 11, 30), Status = "Completed", Price = 45m, Notes = "Front walkway and driveway edges." },
            new { Email = "jordan.ellis@example.com", Service = "Mulching", Date = new DateTime(2026, 12, 7), Status = "Scheduled", Price = 240m, Notes = "Refresh two planting beds." },
            new { Email = "jordan.ellis@example.com", Service = "Irrigation inspection", Date = new DateTime(2026, 12, 10), Status = "Scheduled", Price = 80m, Notes = "Inspect sprinkler coverage for dry patches." },
            new { Email = "taylor.morgan@example.com", Service = "Edging & trimming", Date = new DateTime(2026, 12, 3), Status = "In progress", Price = 65m, Notes = "Trim sidewalks and flowerbed borders." },
            new { Email = "casey.rivera@example.com", Service = "Drainage inspection", Date = new DateTime(2026, 12, 8), Status = "Scheduled", Price = 120m, Notes = "Inspect low spots after heavy rain." },
            new { Email = "riley.harper@example.com", Service = "Gutter cleanup", Date = new DateTime(2026, 12, 9), Status = "Scheduled", Price = 160m, Notes = "Clear debris and check downspouts." },
            new { Email = "samira.patel@example.com", Service = "Fertilization", Date = new DateTime(2026, 11, 25), Status = "Completed", Price = 110m, Notes = "Seasonal lawn treatment." },
            new { Email = "samira.patel@example.com", Service = "Leaf removal", Date = new DateTime(2026, 12, 12), Status = "Scheduled", Price = 140m, Notes = "Backyard leaf cleanup." },
            new { Email = "cameron.reed@example.com", Service = "Landscape installation", Date = new DateTime(2026, 12, 15), Status = "Scheduled", Price = 850m, Notes = "Install plants and fresh mulch around entryway." },
            new { Email = "morgan.blake@example.com", Service = "Lawn mowing", Date = new DateTime(2026, 11, 28), Status = "Completed", Price = 90m, Notes = "Monthly lawn care visit." },
            new { Email = "morgan.blake@example.com", Service = "Edging & trimming", Date = new DateTime(2026, 12, 18), Status = "Cancelled", Price = 50m, Notes = "Customer requested rescheduling." }
        };

        foreach (var job in jobs)
        {
            var customerId = db.Customers.Where(c => c.Email == job.Email).Select(c => c.Id).First();
            if (!db.Jobs.Any(j => j.CustomerId == customerId && j.ServiceType == job.Service && j.ScheduledDate == job.Date))
            {
                db.Jobs.Add(new LandscapingJob
                {
                    CustomerId = customerId,
                    ServiceType = job.Service,
                    ScheduledDate = job.Date,
                    Status = job.Status,
                    EstimatedPrice = job.Price,
                    Notes = job.Notes
                });
            }
        }
        db.SaveChanges();
    }
}
