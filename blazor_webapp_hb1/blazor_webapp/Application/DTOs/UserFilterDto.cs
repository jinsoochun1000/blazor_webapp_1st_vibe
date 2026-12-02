namespace blazor_webapp.Application.DTOs;

public class UserFilterDto
{
    public string? SearchTerm { get; set; }
    public string Role { get; set; } = "ALL";
    public string IsActive { get; set; } = "ALL";
}
