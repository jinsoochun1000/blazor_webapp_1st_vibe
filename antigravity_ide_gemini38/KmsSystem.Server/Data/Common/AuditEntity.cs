namespace KmsSystem.Server.Data.Common;

/// <summary>
/// 등록/수정 추적 감사(Audit) 공통 기본 엔티티
/// </summary>
public abstract class AuditEntity
{
    /// <summary>
    /// 최초 등록자 ID (사번)
    /// </summary>
    public string RegId { get; set; } = "SYSTEM";

    /// <summary>
    /// 최초 등록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 최종 수정자 ID
    /// </summary>
    public string? ModId { get; set; }

    /// <summary>
    /// 최종 수정 일시
    /// </summary>
    public DateTime? ModDt { get; set; }
}
