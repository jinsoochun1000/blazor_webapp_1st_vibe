using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Kms.Shared.Entities;

[Table("SYS_CODE_DETAIL")]
public class SysCodeDetail
{
    [Key]
    [Column("GROUP_ID", Order = 0)]
    [StringLength(50)]
    public string GroupId { get; set; } = string.Empty;

    [Key]
    [Column("CODE", Order = 1)]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Column("CODE_NAME")]
    [StringLength(100)]
    public string CodeName { get; set; } = string.Empty;

    [Column("CODE_VALUE")]
    [StringLength(200)]
    public string? CodeValue { get; set; }

    [Column("ATTR1")]
    [StringLength(100)]
    public string? Attr1 { get; set; }

    [Column("ATTR2")]
    [StringLength(100)]
    public string? Attr2 { get; set; }

    [Column("ATTR3")]
    [StringLength(100)]
    public string? Attr3 { get; set; }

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

    [ForeignKey(nameof(GroupId))]
    [JsonIgnore]
    public virtual SysCodeGroup? CodeGroup { get; set; }
}
