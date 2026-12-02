using blazor_webapp.Application.DTOs;

namespace blazor_webapp.Application.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetUsersAsync(UserFilterDto filter, CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    Task<bool> ToggleUserStatusAsync(string userId, bool currentStatus, CancellationToken cancellationToken = default);
}
