using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class CostRecord
{
    [Key]
    public int CostId { get; set; }

    [Required]
    [StringLength(50)]
    public string RelatedType { get; set; } = string.Empty;

    public int? RelatedAnimalId { get; set; }

    public int? RelatedEnclosureId { get; set; }

    public int? RelatedTaskId { get; set; }

    [StringLength(int.MaxValue)]
    public string? Description { get; set; }

    [Required]
    [Column(TypeName = "decimal(12,2)")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime RecordedAt { get; set; }

    [ForeignKey(nameof(RelatedAnimalId))]
    public virtual Animal? RelatedAnimal { get; set; }

    [ForeignKey(nameof(RelatedEnclosureId))]
    public virtual Enclosure? RelatedEnclosure { get; set; }

    [ForeignKey(nameof(RelatedTaskId))]
    public virtual Task? RelatedTask { get; set; }
}

