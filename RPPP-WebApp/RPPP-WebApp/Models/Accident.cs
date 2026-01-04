using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Accident
{
    [Key]
    public int AccidentId { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime DateOccurred { get; set; }

    [StringLength(int.MaxValue)]
    public string? Description { get; set; }

    [Required]
    public int SeverityId { get; set; }

    [Required]
    public int EnclosureId { get; set; }

    [Required]
    public Guid ReportedBy { get; set; }

    [StringLength(int.MaxValue)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(SeverityId))]
    public virtual AccidentSeverity? AccidentSeverity { get; set; }

    [ForeignKey(nameof(EnclosureId))]
    public virtual Enclosure? Enclosure { get; set; }

    [ForeignKey(nameof(ReportedBy))]
    public virtual Employee? ReportedByEmployee { get; set; }

    public virtual ICollection<AccidentWorker> AccidentWorkers { get; set; } = new List<AccidentWorker>();
    public virtual ICollection<AccidentAnimal> AccidentAnimals { get; set; } = new List<AccidentAnimal>();
}

