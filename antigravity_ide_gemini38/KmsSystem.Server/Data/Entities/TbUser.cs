using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 사용자 및 임직원 계정 엔티티 (TB_USER)
/// </summary>
public class TbUser : AuditEntity
{
    /// <summary>
    /// 사용자 ID / 사번 (PK)
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// 사용자 성명
    /// </summary>
    public string UserNm { get; set; } = null!;

    /// <summary>
    /// 비밀번호 해시
    /// </summary>
    public string UserPwd { get; set; } = null!;

    /// <summary>
    /// 이메일
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// 연락처
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// 소속 부서 ID (FK)
    /// </summary>
    public string DeptId { get; set; } = null!;

    /// <summary>
    /// 직급 / 직책
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// 권한 코드 (ROLE_ADMIN, ROLE_MANAGER, ROLE_USER)
    /// </summary>
    public string RoleCd { get; set; } = "ROLE_USER";

    /// <summary>
    /// 계정 상태 (ACTIVE, INACTIVE, LOCKED)
    /// </summary>
    public string StatusCd { get; set; } = "ACTIVE";

    /// <summary>
    /// 프로필 이미지 경로
    /// </summary>
    public string? ProfileImgUrl { get; set; }

    /// <summary>
    /// 최근 로그인 일시
    /// </summary>
    public DateTime? LastLoginDt { get; set; }

    /// <summary>
    /// 사용 여부 ('Y' / 'N')
    /// </summary>
    public string UseYn { get; set; } = "Y";

    /// <summary>
    /// 소속 부서 내비게이션 프로퍼티
    /// </summary>
    public virtual TbDept Dept { get; set; } = null!;

    /// <summary>
    /// 작성한 지식 문서 컬렉션
    /// </summary>
    public virtual ICollection<TbKmsDoc> WrittenDocuments { get; set; } = new List<TbKmsDoc>();
}
