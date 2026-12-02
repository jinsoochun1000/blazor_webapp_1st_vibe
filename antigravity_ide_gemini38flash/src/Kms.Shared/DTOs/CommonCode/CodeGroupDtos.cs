using System.ComponentModel.DataAnnotations;

namespace Kms.Shared.DTOs.CommonCode;

public class CodeGroupDto
{
    public string GroupId { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string UseYn { get; set; } = "Y";
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public int DetailCount { get; set; }
}

public class CreateCodeGroupDto
{
    [Required(ErrorMessage = "그룹 코드는 필수 입력 항목입니다.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "그룹 코드는 2자 이상 50자 이하로 입력해주세요.")]
    [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "그룹 코드는 영문 대문자, 숫자, 밑줄(_)만 사용 가능합니다.")]
    public string GroupId { get; set; } = string.Empty;

    [Required(ErrorMessage = "그룹명은 필수 입력 항목입니다.")]
    [StringLength(100, ErrorMessage = "그룹명은 최대 100자까지 입력 가능합니다.")]
    public string GroupName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "설명은 최대 500자까지 입력 가능합니다.")]
    public string? Description { get; set; }

    [Required]
    public string UseYn { get; set; } = "Y";

    public int SortOrder { get; set; } = 0;
}

public class UpdateCodeGroupDto
{
    [Required(ErrorMessage = "그룹명은 필수 입력 항목입니다.")]
    [StringLength(100, ErrorMessage = "그룹명은 최대 100자까지 입력 가능합니다.")]
    public string GroupName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "설명은 최대 500자까지 입력 가능합니다.")]
    public string? Description { get; set; }

    [Required]
    public string UseYn { get; set; } = "Y";

    public int SortOrder { get; set; } = 0;
}

public class CodeGroupQueryDto
{
    public string? SearchKeyword { get; set; }
    public string? UseYn { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
