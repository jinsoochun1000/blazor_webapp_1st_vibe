using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blazor_webapp.Domain.Entities;

[Table("TB_USERS")]
public class TbUser
{
    [Key]
    [Column("USER_ID")]
    [MaxLength(50)]
    public string UserId { get; set; } = string.Empty;

    [Column("PASSWORD")]
    [MaxLength(255)]
    public string Password { get; set; } = string.Empty;

    [Column("USER_NAME")]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Column("EMAIL")]
    [MaxLength(150)]
    public string? Email { get; set; }

    [Column("ROLE")]
    [MaxLength(20)]
    public string Role { get; set; } = "USER";

    [Column("IS_ACTIVE")]
    [MaxLength(1)]
    public string IsActive { get; set; } = "Y";

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }
}
