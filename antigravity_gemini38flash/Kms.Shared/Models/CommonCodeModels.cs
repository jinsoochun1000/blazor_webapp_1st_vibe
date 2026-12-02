using System.ComponentModel.DataAnnotations;

namespace Kms.Shared.Models;

public class CommonGroupDto
{
    [Required(ErrorMessage = "그룹 코드를 입력하세요.")]
    [StringLength(50, ErrorMessage = "그룹 코드는 최대 50자입니다.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "그룹명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "그룹명은 최대 200자입니다.")]
    public string GrpNm { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? GrpDesc { get; set; }

    public int DispOrd { get; set; } = 1;

    [Required]
    public string UseYn { get; set; } = "Y";

    public string? RegId { get; set; }
    public DateTime? RegDt { get; set; }
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public int CodeCount { get; set; }
}

public class CreateCommonGroupDto
{
    [Required(ErrorMessage = "그룹 코드를 입력하세요.")]
    [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "그룹 코드는 영문 대문자, 숫자, 언더스코어(_)만 가능합니다.")]
    [StringLength(50, ErrorMessage = "그룹 코드는 최대 50자입니다.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "그룹명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "그룹명은 최대 200자입니다.")]
    public string GrpNm { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? GrpDesc { get; set; }

    public int DispOrd { get; set; } = 1;

    public string UseYn { get; set; } = "Y";
}

public class UpdateCommonGroupDto
{
    [Required(ErrorMessage = "그룹명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "그룹명은 최대 200자입니다.")]
    public string GrpNm { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? GrpDesc { get; set; }

    public int DispOrd { get; set; } = 1;

    public string UseYn { get; set; } = "Y";
}

public class CommonCodeDto
{
    [Required(ErrorMessage = "그룹 코드를 입력하세요.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "상세 코드를 입력하세요.")]
    [StringLength(50, ErrorMessage = "상세 코드는 최대 50자입니다.")]
    public string CdId { get; set; } = string.Empty;

    [Required(ErrorMessage = "코드명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "코드명은 최대 200자입니다.")]
    public string CdNm { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "영문 코드명은 최대 200자입니다.")]
    public string? CdEngNm { get; set; }

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? CdDesc { get; set; }

    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }

    public int DispOrd { get; set; } = 1;

    public string UseYn { get; set; } = "Y";

    public string? RegId { get; set; }
    public DateTime? RegDt { get; set; }
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }
}

public class CreateCommonCodeDto
{
    [Required(ErrorMessage = "그룹 코드를 선택하세요.")]
    public string GrpCd { get; set; } = string.Empty;

    [Required(ErrorMessage = "상세 코드를 입력하세요.")]
    [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "상세 코드는 영문 대문자, 숫자, 언더스코어(_)만 가능합니다.")]
    [StringLength(50, ErrorMessage = "상세 코드는 최대 50자입니다.")]
    public string CdId { get; set; } = string.Empty;

    [Required(ErrorMessage = "코드명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "코드명은 최대 200자입니다.")]
    public string CdNm { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "영문 코드명은 최대 200자입니다.")]
    public string? CdEngNm { get; set; }

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? CdDesc { get; set; }

    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }

    public int DispOrd { get; set; } = 1;

    public string UseYn { get; set; } = "Y";
}

public class UpdateCommonCodeDto
{
    [Required(ErrorMessage = "코드명을 입력하세요.")]
    [StringLength(200, ErrorMessage = "코드명은 최대 200자입니다.")]
    public string CdNm { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "영문 코드명은 최대 200자입니다.")]
    public string? CdEngNm { get; set; }

    [StringLength(1000, ErrorMessage = "설명은 최대 1000자입니다.")]
    public string? CdDesc { get; set; }

    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }

    public int DispOrd { get; set; } = 1;

    public string UseYn { get; set; } = "Y";
}
