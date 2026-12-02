using blazor_webapp.Application.DTOs;

namespace blazor_webapp.Application.Services;

public interface IBoardService
{
    Task<IReadOnlyList<BoardDto>> GetBoardTitlesAsync(BoardFilterDto filter, CancellationToken cancellationToken = default);
    Task<BoardDto?> GetBoardByIdAsync(long boardId, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
}
