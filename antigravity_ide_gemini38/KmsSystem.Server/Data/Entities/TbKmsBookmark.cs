namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 관심 지식 문서 북마크 엔티티 (TB_KMS_BOOKMARK)
/// 복합 기본키: (UserId, DocId)
/// </summary>
public class TbKmsBookmark
{
    /// <summary>
    /// 사용자 ID (PK, FK)
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// 문서 ID (PK, FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 사용자 개인 메모
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 북마크 등록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 사용자
    /// </summary>
    public virtual TbUser User { get; set; } = null!;

    /// <summary>
    /// 지식 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;
}
