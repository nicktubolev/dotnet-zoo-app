using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Task
{
    [Key]
    public int TaskId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(int.MaxValue)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Type { get; set; }

    public Guid? AssignedTo { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? ScheduledAt { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? CompletedAt { get; set; }

    [Required]
    public int StatusId { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? Cost { get; set; }

    [ForeignKey(nameof(AssignedTo))]
    public virtual Employee? AssignedEmployee { get; set; }

    [ForeignKey(nameof(StatusId))]
    public virtual TaskStatus? TaskStatus { get; set; }

    public virtual ICollection<CostRecord> CostRecords { get; set; } = new List<CostRecord>();
}

