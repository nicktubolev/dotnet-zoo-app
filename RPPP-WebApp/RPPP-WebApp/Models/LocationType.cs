using System.ComponentModel.DataAnnotations;

namespace RPPP_WebApp.Models;

public class LocationType
{
    [Key]
    public int TypeId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(int.MaxValue)]
    public string? Description { get; set; }

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
}

