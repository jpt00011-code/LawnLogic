using LawnLogic.Models;

namespace LawnLogic.Data;

public static class DemoData
{
    public static void Seed(LawnLogicDbContext db)
    {
        // Clearly fictional sample data; seeded only for a brand-new database.
        if (db.Customers.Any()) return;
        var a = new Customer { Name = "Sample Customer A", Email = "sample-a@example.com", City = "Okeechobee", State = "FL",
            Latitude = 27.2439, Longitude = -80.8298, Notes = "Demo record - replace or delete." };
        var b = new Customer { Name = "Sample Customer B", Email = "sample-b@example.com", City = "Orlando", State = "FL",
            Latitude = 28.5383, Longitude = -81.3792, Notes = "Demo record - replace or delete." };
        db.Customers.AddRange(a, b);
        db.SaveChanges();
        db.Jobs.AddRange(
            new LandscapingJob { CustomerId = a.Id, ServiceType = "Lawn mowing", ScheduledDate = DateTime.Today.AddDays(1),
                Status = "Scheduled", EstimatedPrice = 85, Notes = "Check the forecast before confirming." },
            new LandscapingJob { CustomerId = b.Id, ServiceType = "Mulching", ScheduledDate = DateTime.Today.AddDays(3),
                Status = "Scheduled", EstimatedPrice = 190 },
            new LandscapingJob { CustomerId = a.Id, ServiceType = "Irrigation inspection", ScheduledDate = DateTime.Today.AddDays(-2),
                Status = "Completed", EstimatedPrice = 65 });
        db.SaveChanges();
    }
}
