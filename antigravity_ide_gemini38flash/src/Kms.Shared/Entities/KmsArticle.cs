using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kms.Shared.Entities;

[Table("KMS_ARTICLE")]
public class KmsArticle
{
    [Key]
    [Column("ARTICLE_ID")]
    public long ArticleId { get; set; }

    [Required]
    [Column("TITLE")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column("CONTENT")]
    public string Content { get; set; } = string.Empty;

    [Column("CATEGORY_CODE")]
    [StringLength(50)]
    public string CategoryCode { get; set; } = "DEV"; // 연동 공통코드 예: DEV(개발), ARCH(아키텍처), BIZ(업무)

    [Column("DOC_TYPE")]
    [StringLength(50)]
    public string DocType { get; set; } = "GUIDE"; // 연동 공통코드: GUIDE(가이드), MANUAL(매뉴얼), TROUBLE(장애대응)

    [Column("SECURITY_LEVEL")]
    [StringLength(50)]
    public string SecurityLevel { get; set; } = "INTERNAL"; // 연동 공통코드: PUBLIC(공개), INTERNAL(사내), CONFIDENTIAL(대외비)

    [Column("TAGS")]
    [StringLength(300)]
    public string? Tags { get; set; }

    [Column("VIEW_COUNT")]
    public int ViewCount { get; set; } = 0;

    [Column("USE_YN")]
    [StringLength(1)]
    public string UseYn { get; set; } = "Y";

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("CREATED_BY")]
    [StringLength(50)]
    public string CreatedBy { get; set; } = "Admin";

    [Column("UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }

    [Column("UPDATED_BY")]
    [StringLength(50)]
    public string? UpdatedBy { get; set; }
}
