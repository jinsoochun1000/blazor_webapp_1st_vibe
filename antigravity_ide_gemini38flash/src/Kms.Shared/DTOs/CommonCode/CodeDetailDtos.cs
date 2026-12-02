using System.ComponentModel.DataAnnotations;

namespace Kms.Shared.DTOs.CommonCode;

public class CodeDetailDto
{
    public string GroupId { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string CodeName { get; set; } = string.Empty;
    public string? CodeValue { get; set; }
    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }
    public string? Description { get; set; }
    public string UseYn { get; set; } = "Y";
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateCodeDetailDto
{
    [Required(ErrorMessage = "그룹 코드는 필수입니다.")]
    public string GroupId { get; set; } = string.Empty;

    [Required(ErrorMessage = "상세 코드는 필수 입력 항목입니다.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "코드는 1자 이상 50자 이하로 입력해주세요.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "코드명은 필수 입력 항목입니다.")]
    [StringLength(100, ErrorMessage = "코드명은 최대 100자까지 입력 가능합니다.")]
    public string CodeName { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "코드값은 최대 200자까지 입력 가능합니다.")]
    public string? CodeValue { get; set; }

    [StringLength(100)]
    public string? Attr1 { get; set; }

    [StringLength(100)]
    public string? Attr2 { get; set; }

    [StringLength(100)]
    public string? Attr3 { get; set; }

    [StringLength(500, ErrorMessage = "설명은 최대 500자까지 입력 가능합니다.")]
    public string? Description { get; set; }

    [Required]
    public string UseYn { get; set; } = "Y";

    public int SortOrder { get; set; } = 0;
}

public class UpdateCodeDetailDto
{
    [Required(ErrorMessage = "코드명은 필수 입력 항목입니다.")]
    [StringLength(100, ErrorMessage = "코드명은 최대 100자까지 입력 가능합니다.")]
    public string CodeName { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "코드값은 최대 200자까지 입력 가능합니다.")]
    public string? CodeValue { get; set; }

    [StringLength(100)]
    public string? Attr1 { get; set; }

    [StringLength(100)]
    public string? Attr2 { get; set; }

    [StringLength(100)]
    public string? Attr3 { get; set; }

    [StringLength(500, ErrorMessage = "설명은 최대 500자까지 입력 가능합니다.")]
    public string? Description { get; set; }

    [Required]
    public string UseYn { get; set; } = "Y";

    public int SortOrder { get; set; } = 0;
}

public class CodeDetailQueryDto
{
    public string? GroupId { get; set; }
    public string? SearchKeyword { get; set; }
    public string? UseYn { get; set; }
}
