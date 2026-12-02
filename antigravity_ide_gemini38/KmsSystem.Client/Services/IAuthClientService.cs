using KmsSystem.Shared.Models;

namespace KmsSystem.Client.Services;

public interface IAuthClientService
{
    UserDto? CurrentUser { get; }
    bool IsAuthenticated { get; }
    event Action? OnChange;

    Task<bool> InitializeAsync();
    Task<LoginResponseDto> LoginAsync(string userId, string password);
    Task LogoutAsync();
}
