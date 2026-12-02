using System.ComponentModel.DataAnnotations;

namespace KmsSystem.Shared.Models;

/// <summary>
/// 공통 코드 그룹 조회 DTO
/// </summary>
public class CommonGroupDto
{
    public string GrpCd { get; set; } = string.Empty;
    public string GrpNm { get; set; } = string.Empty;
    public string? GrpDesc { get; set; }
    public int DispOrd { get; set; }
    public string UseYn { get; set; } = "Y";
    public int DetailCount { get; set; }
    public string RegId { get; set; } = string.Empty;
    public DateTime RegDt { get; set; }
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }
}

/// <summary>
/// 공통 코드 그룹 등록/수정 DTO
/// </summary>
public class CommonGroupSaveDto
{
    [Required(ErrorMessage = "그룹 코드를 입력해 주세요.")]
    [MaxLength(50, ErrorMessage = "그룹 코드는 최대 50자까지 가능합니다.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "그룹명을 입력해 주세요.")]
    [MaxLength(100, ErrorMessage = "그룹명은 최대 100자까지 가능합니다.")]
    public string GrpNm { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "그룹 설명은 최대 500자까지 가능합니다.")]
    public string? GrpDesc { get; set; }

    public int DispOrd { get; set; } = 0;

    [Required]
    public string UseYn { get; set; } = "Y";
}

/// <summary>
/// 공통 상세 코드 조회 DTO
/// </summary>
public class CommonCodeDto
{
    public string GrpCd { get; set; } = string.Empty;
    public string? GrpNm { get; set; }
    public string CdId { get; set; } = string.Empty;
    public string CdNm { get; set; } = string.Empty;
    public string? CdEngNm { get; set; }
    public string? CdDesc { get; set; }
    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }
    public int DispOrd { get; set; }
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = string.Empty;
    public DateTime RegDt { get; set; }
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }
}

/// <summary>
/// 공통 상세 코드 등록/수정 DTO
/// </summary>
public class CommonCodeSaveDto
{
    [Required(ErrorMessage = "상위 그룹 코드가 필요합니다.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "상세 코드를 입력해 주세요.")]
    [MaxLength(50, ErrorMessage = "상세 코드는 최대 50자까지 가능합니다.")]
    public string CdId { get; set; } = string.Empty;

    [Required(ErrorMessage = "상세 코드명을 입력해 주세요.")]
    [MaxLength(100, ErrorMessage = "상세 코드명은 최대 100자까지 가능합니다.")]
    public string CdNm { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "영문 코드명은 최대 100자까지 가능합니다.")]
    public string? CdEngNm { get; set; }

    [MaxLength(500, ErrorMessage = "코드 설명은 최대 500자까지 가능합니다.")]
    public string? CdDesc { get; set; }

    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }

    public int DispOrd { get; set; } = 0;

    [Required]
    public string UseYn { get; set; } = "Y";
}
