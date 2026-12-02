using blazor_webapp.Application.DTOs;
using blazor_webapp.Application.Services;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace blazor_webapp.Application.ViewModels;

public class BoardListViewModel(
    IBoardService boardService,
    ISnackbar snackbar,
    ILogger<BoardListViewModel> logger)
{
    public BoardFilterDto Filter { get; } = new();
    public IReadOnlyList<BoardDto> Boards { get; private set; } = [];
    public bool IsLoading { get; private set; }
    public int TotalCount { get; private set; }

    public BoardDto? SelectedBoard { get; private set; }
    public bool IsDetailDialogOpen { get; set; }

    public async Task InitializeAsync()
    {
        await LoadBoardsAsync();
    }

    public async Task LoadBoardsAsync()
    {
        IsLoading = true;
        try
        {
            logger.LogInformation("Loading board list in BoardListViewModel with SearchTerm='{SearchTerm}'", Filter.SearchTerm);
            Boards = await boardService.GetBoardTitlesAsync(Filter);
            TotalCount = Boards.Count;
            snackbar.Add($"게시판 목록 {TotalCount}건을 성공적으로 불러왔습니다.", Severity.Success);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while loading boards in BoardListViewModel.");
            snackbar.Add($"게시판 목록 조회 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ResetFilterAsync()
    {
        Filter.SearchTerm = string.Empty;
        await LoadBoardsAsync();
    }

    public void ViewDetail(BoardDto board)
    {
        SelectedBoard = board;
        IsDetailDialogOpen = true;
    }

    public void CloseDetailDialog()
    {
        IsDetailDialogOpen = false;
        SelectedBoard = null;
    }
}
