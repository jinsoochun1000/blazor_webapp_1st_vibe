namespace blazor_webapp.Application.DTOs;

public record UserDto
{
    public string UserId { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string Role { get; init; } = string.Empty;
    public string IsActive { get; init; } = "Y";
    public bool IsActiveBool => IsActive == "Y";
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    public string CreatedAtFormatted => CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
    public string? UpdatedAtFormatted => UpdatedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "-";
}
