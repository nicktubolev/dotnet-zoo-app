using System.ComponentModel.DataAnnotations;

namespace RPPP_WebApp.Models;

public class EmployeeStatus
{
    [Key]
    public int StatusId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

