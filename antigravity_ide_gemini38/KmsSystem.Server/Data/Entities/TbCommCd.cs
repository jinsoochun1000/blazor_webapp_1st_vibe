using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 공통 상세 코드 엔티티 (TB_COMM_CD)
/// 복합 기본키: (GrpCd, CdId)
/// </summary>
public class TbCommCd : AuditEntity
{
    /// <summary>
    /// 공통 코드 그룹 ID (PK, FK)
    /// </summary>
    public string GrpCd { get; set; } = null!;

    /// <summary>
    /// 상세 코드 ID (PK)
    /// </summary>
    public string CdId { get; set; } = null!;

    /// <summary>
    /// 코드 명 (한글)
    /// </summary>
    public string CdNm { get; set; } = null!;

    /// <summary>
    /// 코드 영문명
    /// </summary>
    public string? CdEngNm { get; set; }

    /// <summary>
    /// 코드 상세 설명
    /// </summary>
    public string? CdDesc { get; set; }

    /// <summary>
    /// 추가 속성 1 (MudBlazor 아이콘, Hex 색상, 상태 태그 등)
    /// </summary>
    public string? Attr1 { get; set; }

    /// <summary>
    /// 추가 속성 2
    /// </summary>
    public string? Attr2 { get; set; }

    /// <summary>
    /// 추가 속성 3
    /// </summary>
    public string? Attr3 { get; set; }

    /// <summary>
    /// 정렬 순서
    /// </summary>
    public int DispOrd { get; set; } = 0;

    /// <summary>
    /// 사용 여부 ('Y' / 'N')
    /// </summary>
    public string UseYn { get; set; } = "Y";

    /// <summary>
    /// 상위 코드 그룹 내비게이션 프로퍼티
    /// </summary>
    public virtual TbCommGrp Group { get; set; } = null!;
}
