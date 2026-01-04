using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class GuidedTour
{
    [Key]
    public int TourId { get; set; }

    [Required]
    public Guid GuideId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime DateScheduled { get; set; }

    public int? DurationMinutes { get; set; }

    public int? VisitorsCount { get; set; }

    [StringLength(int.MaxValue)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(GuideId))]
    public virtual Employee? GuideEmployee { get; set; }
}

