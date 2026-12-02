using blazor_webapp.Application.DTOs;
using blazor_webapp.Domain.Entities;
using blazor_webapp.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace blazor_webapp.Application.Services;

public class UserService(
    IUserRepository userRepository,
    ILogger<UserService> logger) : IUserService
{
    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(UserFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation("Retrieving users list with filter: SearchTerm='{SearchTerm}', Role='{Role}', IsActive='{IsActive}'",
                filter.SearchTerm, filter.Role, filter.IsActive);

            var users = await userRepository.SearchUsersAsync(
                filter.SearchTerm,
                filter.Role,
                filter.IsActive,
                cancellationToken);

            return users.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve users with filter {Filter}", filter);
            throw;
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation("Retrieving user details for ID: {UserId}", userId);
            var user = await userRepository.GetUserByIdAsync(userId, cancellationToken);
            return user is null ? null : MapToDto(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve user with ID {UserId}", userId);
            throw;
        }
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await userRepository.GetTotalCountAsync(cancellationToken);
    }

    public async Task<bool> ToggleUserStatusAsync(string userId, bool currentStatus, CancellationToken cancellationToken = default)
    {
        var nextStatus = currentStatus ? "N" : "Y";
        logger.LogInformation("Toggling user status for {UserId}: {Current} -> {Next}", userId, currentStatus ? "Y" : "N", nextStatus);
        return await userRepository.UpdateUserStatusAsync(userId, nextStatus, cancellationToken);
    }

    private static UserDto MapToDto(TbUser entity) => new()
    {
        UserId = entity.UserId,
        UserName = entity.UserName,
        Email = entity.Email,
        Role = entity.Role,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };
}
