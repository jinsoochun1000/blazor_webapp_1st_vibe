using blazor_webapp.Domain.Entities;

namespace blazor_webapp.Domain.Repositories;

public interface IBoardRepository
{
    Task<IReadOnlyList<TbBoard>> GetBoardTitlesAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
    Task<TbBoard?> GetBoardByIdAsync(long boardId, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
}
