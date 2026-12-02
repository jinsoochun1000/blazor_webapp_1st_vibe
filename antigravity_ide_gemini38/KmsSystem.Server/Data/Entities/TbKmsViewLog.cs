namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 열람 이력 및 통계 엔티티 (TB_KMS_VIEW_LOG)
/// </summary>
public class TbKmsViewLog
{
    /// <summary>
    /// 로그 ID (PK, Identity)
    /// </summary>
    public long LogId { get; set; }

    /// <summary>
    /// 열람한 문서 ID (FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 열람한 사용자 ID (FK)
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// 클라이언트 IP 주소
    /// </summary>
    public string? ClientIp { get; set; }

    /// <summary>
    /// User Agent 정보
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 열람 일시
    /// </summary>
    public DateTime ViewDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 열람 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;

    /// <summary>
    /// 열람 사용자
    /// </summary>
    public virtual TbUser User { get; set; } = null!;
}
