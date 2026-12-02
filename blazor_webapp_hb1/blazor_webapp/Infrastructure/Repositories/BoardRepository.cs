using System.Data;
using System.Text;
using blazor_webapp.Domain.Entities;
using blazor_webapp.Domain.Repositories;
using blazor_webapp.Infrastructure.Persistence;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace blazor_webapp.Infrastructure.Repositories;

public class BoardRepository(
    IDbConnectionFactory connectionFactory,
    IDbContextFactory<AppDbContext> dbContextFactory,
    ILogger<BoardRepository> logger) : IBoardRepository
{
    public async Task<IReadOnlyList<TbBoard>> GetBoardTitlesAsync(string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Querying board list using Dapper with SearchTerm='{SearchTerm}'.", searchTerm);
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var sqlBuilder = new StringBuilder("""
            SELECT 
                BOARD_ID AS BoardId,
                TITLE AS Title,
                CONTENT AS Content,
                WRITER_ID AS WriterId,
                CATEGORY AS Category,
                VIEW_COUNT AS ViewCount,
                CREATED_AT AS CreatedAt,
                UPDATED_AT AS UpdatedAt
            FROM TB_BOARD
            WHERE 1=1
            """);

        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            sqlBuilder.Append(" AND LOWER(TITLE) LIKE :SearchTerm");
            parameters.Add("SearchTerm", $"%{searchTerm.Trim().ToLowerInvariant()}%");
        }

        sqlBuilder.Append(" ORDER BY BOARD_ID DESC");

        var command = new CommandDefinition(sqlBuilder.ToString(), parameters, cancellationToken: cancellationToken);
        var boards = await connection.QueryAsync<TbBoard>(command);
        return boards.AsList();
    }

    public async Task<TbBoard?> GetBoardByIdAsync(long boardId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching board by BoardId: {BoardId} using EF Core DbContextFactory.", boardId);
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Boards.AsNoTracking().FirstOrDefaultAsync(b => b.BoardId == boardId, cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        const string sql = "SELECT COUNT(1) FROM TB_BOARD";
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(command);
    }
}
