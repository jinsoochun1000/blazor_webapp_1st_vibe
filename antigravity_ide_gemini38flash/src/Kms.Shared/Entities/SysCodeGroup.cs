using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Kms.Shared.Entities;

[Table("SYS_CODE_GROUP")]
public class SysCodeGroup
{
    [Key]
    [Column("GROUP_ID")]
    [StringLength(50)]
    public string GroupId { get; set; } = string.Empty;

    [Required]
    [Column("GROUP_NAME")]
    [StringLength(100)]
    public string GroupName { get; set; } = string.Empty;

    [Column("DESCRIPTION")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [Column("USE_YN")]
    [StringLength(1)]
    public string UseYn { get; set; } = "Y";

    [Column("SORT_ORDER")]
    public int SortOrder { get; set; } = 0;

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("CREATED_BY")]
    [StringLength(50)]
    public string CreatedBy { get; set; } = "SYSTEM";

    [Column("UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }

    [Column("UPDATED_BY")]
    [StringLength(50)]
    public string? UpdatedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<SysCodeDetail> CodeDetails { get; set; } = new List<SysCodeDetail>();
}
