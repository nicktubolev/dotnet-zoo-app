using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Enclosure
{
    [Key]
    public int EnclosureId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int LocationId { get; set; }

    [StringLength(150)]
    public string? Type { get; set; }

    public double? AreaSqM { get; set; }

    [StringLength(int.MaxValue)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(LocationId))]
    public virtual Location? Location { get; set; }

    public virtual ICollection<EnclosureObject> EnclosureObjects { get; set; } = new List<EnclosureObject>();
    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();
    public virtual ICollection<Accident> Accidents { get; set; } = new List<Accident>();
    public virtual ICollection<CostRecord> CostRecords { get; set; } = new List<CostRecord>();
}

