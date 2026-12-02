using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 공통 코드 그룹 마스터 엔티티 (TB_COMM_GRP)
/// </summary>
public class TbCommGrp : AuditEntity
{
    /// <summary>
    /// 그룹 코드 (PK)
    /// </summary>
    public string GrpCd { get; set; } = null!;

    /// <summary>
    /// 그룹 명
    /// </summary>
    public string GrpNm { get; set; } = null!;

    /// <summary>
    /// 그룹 설명
    /// </summary>
    public string? GrpDesc { get; set; }

    /// <summary>
    /// 화면 표시 정렬 순서
    /// </summary>
    public int DispOrd { get; set; } = 0;

    /// <summary>
    /// 사용 여부 ('Y' / 'N')
    /// </summary>
    public string UseYn { get; set; } = "Y";

    /// <summary>
    /// 하위 상세 코드 컬렉션
    /// </summary>
    public virtual ICollection<TbCommCd> DetailCodes { get; set; } = new List<TbCommCd>();
}
