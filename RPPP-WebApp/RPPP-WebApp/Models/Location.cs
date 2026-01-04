using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Location
{
    [Key]
    public int LocationId { get; set; }

    [Required]
    public int TypeId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(int.MaxValue)]
    public string? Description { get; set; }

    [ForeignKey(nameof(TypeId))]
    public virtual LocationType? LocationType { get; set; }

    public virtual ICollection<Enclosure> Enclosures { get; set; } = new List<Enclosure>();
}

