using System.ComponentModel.DataAnnotations;

namespace RPPP_WebApp.Models;

public class AnimalStatus
{
    [Key]
    public int StatusId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();
}

