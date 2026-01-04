using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RPPP_WebApp.Models;

public class EnclosureObject
{
    [Key]
    public int ObjectId { get; set; }

    [Required]
    public int EnclosureId { get; set; }

    [Required]
    public int ObjectTypeId { get; set; }

    public int? Quantity { get; set; }

    [StringLength(int.MaxValue)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(EnclosureId))]
    public virtual Enclosure? Enclosure { get; set; }

    [ForeignKey(nameof(ObjectTypeId))]
    public virtual ObjectType? ObjectType { get; set; }
}

