using System.ComponentModel.DataAnnotations;

namespace LawnLogic.Models;

public class LandscapingJob
{
    public int Id { get; set; }

    [Range(1, int.MaxValue), Display(Name = "Customer")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required, StringLength(60), Display(Name = "Service")]
    public string ServiceType { get; set; } = "Lawn mowing";

    [Required, DataType(DataType.Date), Display(Name = "Scheduled date")]
    public DateTime ScheduledDate { get; set; } = DateTime.Today;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Scheduled";

    [Range(typeof(decimal), "0", "999999"), DataType(DataType.Currency), Display(Name = "Estimated price")]
    public decimal EstimatedPrice { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
