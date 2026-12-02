namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 버전 및 수정 이력 엔티티 (TB_KMS_DOC_HIST)
/// </summary>
public class TbKmsDocHist
{
    /// <summary>
    /// 이력 고유 식별자 (PK, Identity)
    /// </summary>
    public long HistId { get; set; }

    /// <summary>
    /// 대상 지식 문서 ID (FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 변경 당시 버전 번호
    /// </summary>
    public string VersionNo { get; set; } = null!;

    /// <summary>
    /// 변경 당시 문서 제목
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// 변경 당시 문서 요약
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// 변경 당시 문서 본문
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 개정 및 수정 사유
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// 수정자 사번/ID (FK)
    /// </summary>
    public string RegId { get; set; } = null!;

    /// <summary>
    /// 기록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 대상 지식 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;

    /// <summary>
    /// 수정자
    /// </summary>
    public virtual TbUser Modifier { get; set; } = null!;
}
