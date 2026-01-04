using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class AccidentWorker
{
    [Required]
    [StringLength(200)]
    public string WorkerRole { get; set; } = string.Empty;

    [Required]
    public int AccidentId { get; set; }

    [Required]
    public Guid WorkerId { get; set; }

    [ForeignKey(nameof(AccidentId))]
    public virtual Accident? Accident { get; set; }

    [ForeignKey(nameof(WorkerId))]
    public virtual Employee? Worker { get; set; }
}

