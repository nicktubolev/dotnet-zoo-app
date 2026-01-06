using System.ComponentModel.DataAnnotations;

namespace RPPP_WebApp.Models;

public class TaskStatus
{
    [Key]
    public int StatusId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}

