using System.ComponentModel.DataAnnotations;

namespace RPPP_WebApp.Models;

public class AccidentSeverity
{
    [Key]
    public int SeverityId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<Accident> Accidents { get; set; } = new List<Accident>();
}

