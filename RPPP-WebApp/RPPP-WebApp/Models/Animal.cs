using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Animal
{
    [Key]
    public int AnimalId { get; set; }

    [StringLength(150)]
    public string? Nickname { get; set; }

    [StringLength(100)]
    public string? SerialNumber { get; set; }

    [Required]
    public bool IsGroup { get; set; }

    public int? GroupCount { get; set; }

    [Required]
    public int StatusId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? AcquisitionDate { get; set; }

    [StringLength(150)]
    public string? AcquisitionMethod { get; set; }

    [StringLength(150)]
    public string? Origin { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? MaintenanceCost { get; set; }

    [Required]
    public int EnclosureId { get; set; }

    [StringLength(int.MaxValue)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(StatusId))]
    public virtual AnimalStatus? AnimalStatus { get; set; }

    [ForeignKey(nameof(EnclosureId))]
    public virtual Enclosure? Enclosure { get; set; }

    public virtual ICollection<AccidentAnimal> AccidentAnimals { get; set; } = new List<AccidentAnimal>();
    public virtual ICollection<CostRecord> CostRecords { get; set; } = new List<CostRecord>();
}

