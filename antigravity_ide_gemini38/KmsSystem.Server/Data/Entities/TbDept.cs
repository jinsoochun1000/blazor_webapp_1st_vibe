using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 부서 및 조직 정보 엔티티 (TB_DEPT)
/// </summary>
public class TbDept : AuditEntity
{
    /// <summary>
    /// 부서 코드 ID (PK)
    /// </summary>
    public string DeptId { get; set; } = null!;

    /// <summary>
    /// 부서명
    /// </summary>
    public string DeptNm { get; set; } = null!;

    /// <summary>
    /// 상위 부서 코드 ID
    /// </summary>
    public string? UpperDeptId { get; set; }

    /// <summary>
    /// 조직 계층 레벨 (1: 본부, 2: 부서, 3: 팀)
    /// </summary>
    public int DeptLvl { get; set; } = 1;

    /// <summary>
    /// 정렬 순서
    /// </summary>
    public int DispOrd { get; set; } = 0;

    /// <summary>
    /// 사용 여부 ('Y' / 'N')
    /// </summary>
    public string UseYn { get; set; } = "Y";

    /// <summary>
    /// 상위 부서
    /// </summary>
    public virtual TbDept? UpperDept { get; set; }

    /// <summary>
    /// 하위 부서 컬렉션
    /// </summary>
    public virtual ICollection<TbDept> SubDepts { get; set; } = new List<TbDept>();

    /// <summary>
    /// 소속 사용자 컬렉션
    /// </summary>
    public virtual ICollection<TbUser> Users { get; set; } = new List<TbUser>();
}
