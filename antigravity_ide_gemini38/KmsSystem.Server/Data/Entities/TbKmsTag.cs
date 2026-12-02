namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 태그 마스터 엔티티 (TB_KMS_TAG)
/// </summary>
public class TbKmsTag
{
    /// <summary>
    /// 태그 식별자 (PK, Identity)
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 태그명 (Unique)
    /// </summary>
    public string TagNm { get; set; } = null!;

    /// <summary>
    /// 태그 테마 색상 Hex
    /// </summary>
    public string? TagColor { get; set; } = "#594AE2";

    /// <summary>
    /// 문서 인용 횟수
    /// </summary>
    public int UsageCnt { get; set; } = 0;

    /// <summary>
    /// 생성 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 문서 매핑 목록
    /// </summary>
    public virtual ICollection<TbKmsDocTag> DocTags { get; set; } = new List<TbKmsDocTag>();
}
