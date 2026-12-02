using System.Data;
using System.Text;
using blazor_webapp.Domain.Entities;
using blazor_webapp.Domain.Repositories;
using blazor_webapp.Infrastructure.Persistence;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace blazor_webapp.Infrastructure.Repositories;

public class UserRepository(
    IDbConnectionFactory connectionFactory,
    IDbContextFactory<AppDbContext> dbContextFactory,
    ILogger<UserRepository> logger) : IUserRepository
{
    public async Task<IReadOnlyList<TbUser>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Querying all users using Dapper.");
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT 
                USER_ID AS UserId,
                PASSWORD AS Password,
                USER_NAME AS UserName,
                EMAIL AS Email,
                ROLE AS Role,
                IS_ACTIVE AS IsActive,
                CREATED_AT AS CreatedAt,
                UPDATED_AT AS UpdatedAt
            FROM TB_USERS
            ORDER BY CREATED_AT DESC
            """;

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var users = await connection.QueryAsync<TbUser>(command);
        return users.AsList();
    }

    public async Task<IReadOnlyList<TbUser>> SearchUsersAsync(
        string? searchTerm, 
        string? role, 
        string? isActive, 
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Searching users with filters: SearchTerm='{SearchTerm}', Role='{Role}', IsActive='{IsActive}'", 
            searchTerm, role, isActive);

        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sqlBuilder = new StringBuilder("""
            SELECT 
                USER_ID AS UserId,
                PASSWORD AS Password,
                USER_NAME AS UserName,
                EMAIL AS Email,
                ROLE AS Role,
                IS_ACTIVE AS IsActive,
                CREATED_AT AS CreatedAt,
                UPDATED_AT AS UpdatedAt
            FROM TB_USERS
            WHERE 1=1
            """);

        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            sqlBuilder.Append(" AND (LOWER(USER_ID) LIKE :SearchTerm OR LOWER(USER_NAME) LIKE :SearchTerm OR LOWER(EMAIL) LIKE :SearchTerm)");
            parameters.Add("SearchTerm", $"%{searchTerm.Trim().ToLowerInvariant()}%");
        }

        if (!string.IsNullOrWhiteSpace(role) && role != "ALL")
        {
            sqlBuilder.Append(" AND ROLE = :Role");
            parameters.Add("Role", role.Trim());
        }

        if (!string.IsNullOrWhiteSpace(isActive) && isActive != "ALL")
        {
            sqlBuilder.Append(" AND IS_ACTIVE = :IsActive");
            parameters.Add("IsActive", isActive.Trim());
        }

        sqlBuilder.Append(" ORDER BY CREATED_AT DESC");

        var command = new CommandDefinition(sqlBuilder.ToString(), parameters, cancellationToken: cancellationToken);
        var users = await connection.QueryAsync<TbUser>(command);
        return users.AsList();
    }

    public async Task<TbUser?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching user by ID: {UserId} using EF Core DbContextFactory.", userId);
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        const string sql = "SELECT COUNT(1) FROM TB_USERS";
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> UpdateUserStatusAsync(string userId, string isActive, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Updating user {UserId} active status to '{IsActive}' using EF Core DbContextFactory.", userId, isActive);
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var user = await context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        if (user is null)
        {
            logger.LogWarning("User with ID {UserId} not found for status update.", userId);
            return false;
        }

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await context.SaveChangesAsync(cancellationToken);
        return result > 0;
    }
}
