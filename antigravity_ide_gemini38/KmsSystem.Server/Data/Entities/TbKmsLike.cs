namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 추천/좋아요 엔티티 (TB_KMS_LIKE)
/// 복합 기본키: (DocId, UserId)
/// </summary>
public class TbKmsLike
{
    /// <summary>
    /// 문서 ID (PK, FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 사용자 ID (PK, FK)
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// 추천 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 지식 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;

    /// <summary>
    /// 사용자
    /// </summary>
    public virtual TbUser User { get; set; } = null!;
}
