using blazor_webapp.Domain.Entities;

namespace blazor_webapp.Domain.Repositories;

public interface IUserRepository
{
    Task<IReadOnlyList<TbUser>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TbUser>> SearchUsersAsync(string? searchTerm, string? role, string? isActive, CancellationToken cancellationToken = default);
    Task<TbUser?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateUserStatusAsync(string userId, string isActive, CancellationToken cancellationToken = default);
}
