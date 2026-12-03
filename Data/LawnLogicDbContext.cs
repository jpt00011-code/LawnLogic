using LawnLogic.Models;
using Microsoft.EntityFrameworkCore;

namespace LawnLogic.Data;

public class LawnLogicDbContext : DbContext
{
    public LawnLogicDbContext(DbContextOptions<LawnLogicDbContext> options) : base(options) { }
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<LandscapingJob> Jobs => Set<LandscapingJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasMany(c => c.Jobs).WithOne(j => j.Customer)
            .HasForeignKey(j => j.CustomerId).OnDelete(DeleteBehavior.Restrict);
        base.OnModelCreating(modelBuilder);
    }
}
