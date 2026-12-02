using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace blazor_webapp.Domain.Entities;

[Table("TB_BOARD")]
public class TbBoard
{
    [Key]
    [Column("BOARD_ID")]
    public long BoardId { get; set; }

    [Column("TITLE")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Column("CONTENT")]
    public string Content { get; set; } = string.Empty;

    [Column("WRITER_ID")]
    [MaxLength(50)]
    public string WriterId { get; set; } = string.Empty;

    [Column("CATEGORY")]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Column("VIEW_COUNT")]
    public long ViewCount { get; set; }

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; }

    [Column("UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }
}
