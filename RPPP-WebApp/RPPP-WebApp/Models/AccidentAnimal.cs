using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class AccidentAnimal
{
    [StringLength(200)]
    public string? RoleInAccident { get; set; }

    [StringLength(int.MaxValue)]
    public string? InjuryDescription { get; set; }

    [Required]
    public int AccidentId { get; set; }

    [Required]
    public int AnimalId { get; set; }

    [ForeignKey(nameof(AccidentId))]
    public virtual Accident? Accident { get; set; }

    [ForeignKey(nameof(AnimalId))]
    public virtual Animal? Animal { get; set; }
}

