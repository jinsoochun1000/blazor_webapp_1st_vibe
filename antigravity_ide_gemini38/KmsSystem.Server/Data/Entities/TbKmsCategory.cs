using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 카테고리 계층 트리 엔티티 (TB_KMS_CATEGORY)
/// </summary>
public class TbKmsCategory : AuditEntity
{
    /// <summary>
    /// 카테고리 고유 식별자 (PK, Identity)
    /// </summary>
    public int CatId { get; set; }

    /// <summary>
    /// 상위 카테고리 ID
    /// </summary>
    public int? UpperCatId { get; set; }

    /// <summary>
    /// 카테고리명
    /// </summary>
    public string CatNm { get; set; } = null!;

    /// <summary>
    /// 카테고리 설명
    /// </summary>
    public string? CatDesc { get; set; }

    /// <summary>
    /// 계층 레벨 (1: 대분류, 2: 중분류, 3: 소분류)
    /// </summary>
    public int CatLvl { get; set; } = 1;

    /// <summary>
    /// MudBlazor / Material Icon 명칭
    /// </summary>
    public string? IconNm { get; set; }

    /// <summary>
    /// 테마 색상 Hex 코드 (예: #594AE2)
    /// </summary>
    public string? ColorHex { get; set; }

    /// <summary>
    /// 정렬 순서
    /// </summary>
    public int DispOrd { get; set; } = 0;

    /// <summary>
    /// 사용 여부 ('Y' / 'N')
    /// </summary>
    public string UseYn { get; set; } = "Y";

    /// <summary>
    /// 상위 카테고리
    /// </summary>
    public virtual TbKmsCategory? UpperCategory { get; set; }

    /// <summary>
    /// 하위 카테고리 컬렉션
    /// </summary>
    public virtual ICollection<TbKmsCategory> SubCategories { get; set; } = new List<TbKmsCategory>();

    /// <summary>
    /// 소속 지식 문서 목록
    /// </summary>
    public virtual ICollection<TbKmsDoc> Documents { get; set; } = new List<TbKmsDoc>();
}
