using System.ComponentModel.DataAnnotations;

namespace Kms.Shared.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "아이디를 입력하세요.")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "비밀번호를 입력하세요.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string DeptId { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string RoleCd { get; set; } = string.Empty;
    public string? ProfileImgUrl { get; set; }
    public string Token { get; set; } = string.Empty;

    public UserProfileDto ToUserProfile() => new()
    {
        UserId = UserId,
        UserName = UserName,
        Email = Email,
        Phone = Phone,
        DeptId = DeptId,
        DeptName = DeptName,
        Position = Position,
        RoleCd = RoleCd,
        ProfileImgUrl = ProfileImgUrl
    };
}

public class UserProfileDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string DeptId { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string RoleCd { get; set; } = string.Empty;
    public string? ProfileImgUrl { get; set; }
    public DateTime? LastLoginDt { get; set; }
}
