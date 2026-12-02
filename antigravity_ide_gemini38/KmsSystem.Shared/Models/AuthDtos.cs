using System.ComponentModel.DataAnnotations;

namespace KmsSystem.Shared.Models;

/// <summary>
/// 로그인 요청 DTO
/// </summary>
public class LoginRequestDto
{
    [Required(ErrorMessage = "아이디를 입력해 주세요.")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "비밀번호를 입력해 주세요.")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// 로그인 응답 DTO
/// </summary>
public class LoginResponseDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserDto? User { get; set; }
    public string? Token { get; set; }
}

/// <summary>
/// 사용자 정보 DTO
/// </summary>
public class UserDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserNm { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string DeptId { get; set; } = string.Empty;
    public string? DeptNm { get; set; }
    public string? Position { get; set; }
    public string RoleCd { get; set; } = "ROLE_USER";
    public string StatusCd { get; set; } = "ACTIVE";
    public string? ProfileImgUrl { get; set; }
    public DateTime? LastLoginDt { get; set; }
}
