using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<UserDto?> GetUserByIdAsync(string userId);
}
