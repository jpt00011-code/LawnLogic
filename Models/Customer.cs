using System.ComponentModel.DataAnnotations;

namespace LawnLogic.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Customer name")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [Phone, StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(150), Display(Name = "Street address")]
    public string? StreetAddress { get; set; }

    [Required, StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2)]
    public string State { get; set; } = "FL";

    [Range(-90.0, 90.0)]
    public double? Latitude { get; set; }

    [Range(-180.0, 180.0)]
    public double? Longitude { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public ICollection<LandscapingJob> Jobs { get; set; } = new List<LandscapingJob>();
}
