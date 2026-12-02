namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 문서-태그 다대다(N:M) 연결 엔티티 (TB_KMS_DOC_TAG)
/// 복합 기본키: (DocId, TagId)
/// </summary>
public class TbKmsDocTag
{
    /// <summary>
    /// 문서 ID (PK, FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 태그 ID (PK, FK)
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 연결 등록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 지식 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;

    /// <summary>
    /// 태그
    /// </summary>
    public virtual TbKmsTag Tag { get; set; } = null!;
}
