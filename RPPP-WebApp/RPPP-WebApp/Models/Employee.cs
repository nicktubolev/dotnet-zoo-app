using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class Employee
{
    [Key]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(150)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(200)]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    public int RoleId { get; set; }

    [Required]
    public int EmploymentTypeId { get; set; }

    [Required]
    public int StatusId { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [DataType(DataType.Date)]
    public DateTime? HireDate { get; set; }

    [StringLength(int.MaxValue)]
    public string? Skills { get; set; }

    [StringLength(int.MaxValue)]
    public string? Licenses { get; set; }

    [DataType(DataType.Date)]
    public DateTime? LicenseExpiration { get; set; }

    [StringLength(100)]
    public string? WorkingHours { get; set; }

    public bool? Availability { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? CreatedAt { get; set; }

    [StringLength(int.MaxValue)]
    public string? Note { get; set; }

    [ForeignKey(nameof(RoleId))]
    public virtual Role? Role { get; set; }

    [ForeignKey(nameof(EmploymentTypeId))]
    public virtual EmploymentType? EmploymentType { get; set; }

    [ForeignKey(nameof(StatusId))]
    public virtual EmployeeStatus? EmployeeStatus { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
    public virtual ICollection<GuidedTour> GuidedTours { get; set; } = new List<GuidedTour>();
    public virtual ICollection<Accident> Accidents { get; set; } = new List<Accident>();
    public virtual ICollection<AccidentWorker> AccidentWorkers { get; set; } = new List<AccidentWorker>();
}

