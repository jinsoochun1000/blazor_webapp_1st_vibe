using blazor_webapp.Application.DTOs;
using blazor_webapp.Domain.Entities;
using blazor_webapp.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace blazor_webapp.Application.Services;

public class BoardService(
    IBoardRepository boardRepository,
    ILogger<BoardService> logger) : IBoardService
{
    public async Task<IReadOnlyList<BoardDto>> GetBoardTitlesAsync(BoardFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation("Retrieving board titles list with filter: SearchTerm='{SearchTerm}'", filter.SearchTerm);

            var boards = await boardRepository.GetBoardTitlesAsync(filter.SearchTerm, cancellationToken);
            return boards.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve board titles with search term: {SearchTerm}", filter.SearchTerm);
            throw;
        }
    }

    public async Task<BoardDto?> GetBoardByIdAsync(long boardId, CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation("Retrieving board details for BoardId: {BoardId}", boardId);
            var board = await boardRepository.GetBoardByIdAsync(boardId, cancellationToken);
            return board is null ? null : MapToDto(board);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve board with BoardId: {BoardId}", boardId);
            throw;
        }
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await boardRepository.GetTotalCountAsync(cancellationToken);
    }

    private static BoardDto MapToDto(TbBoard entity) => new()
    {
        BoardId = entity.BoardId,
        Title = entity.Title,
        Content = entity.Content,
        WriterId = entity.WriterId,
        Category = entity.Category,
        ViewCount = entity.ViewCount,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };
}
