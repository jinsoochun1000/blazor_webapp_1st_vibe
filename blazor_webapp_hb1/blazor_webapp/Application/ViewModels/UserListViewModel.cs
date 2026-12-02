using blazor_webapp.Application.DTOs;
using blazor_webapp.Application.Services;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace blazor_webapp.Application.ViewModels;

public class UserListViewModel(
    IUserService userService,
    ISnackbar snackbar,
    ILogger<UserListViewModel> logger)
{
    public UserFilterDto Filter { get; } = new();
    public IReadOnlyList<UserDto> Users { get; private set; } = [];
    public bool IsLoading { get; private set; }
    public int TotalCount { get; private set; }
    public int ActiveCount => Users.Count(u => u.IsActiveBool);
    public int AdminCount => Users.Count(u => u.Role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase));
    public int ManagerCount => Users.Count(u => u.Role.Equals("MANAGER", StringComparison.OrdinalIgnoreCase));

    public UserDto? SelectedUser { get; private set; }
    public bool IsDetailDialogOpen { get; set; }

    public async Task InitializeAsync()
    {
        await LoadUsersAsync();
    }

    public async Task LoadUsersAsync()
    {
        IsLoading = true;
        try
        {
            logger.LogInformation("Loading users list in UserListViewModel.");
            Users = await userService.GetUsersAsync(Filter);
            TotalCount = Users.Count;
            snackbar.Add($"회원 목록 {TotalCount}건을 성공적으로 불러왔습니다.", Severity.Success);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while loading users in UserListViewModel.");
            snackbar.Add($"회원 목록 조회 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ResetFilterAsync()
    {
        Filter.SearchTerm = string.Empty;
        Filter.Role = "ALL";
        Filter.IsActive = "ALL";
        await LoadUsersAsync();
    }

    public void ViewDetail(UserDto user)
    {
        SelectedUser = user;
        IsDetailDialogOpen = true;
    }

    public void CloseDetailDialog()
    {
        IsDetailDialogOpen = false;
        SelectedUser = null;
    }

    public async Task ToggleStatusAsync(UserDto user)
    {
        try
        {
            var targetStatus = !user.IsActiveBool;
            var success = await userService.ToggleUserStatusAsync(user.UserId, user.IsActiveBool);
            if (success)
            {
                snackbar.Add($"[{user.UserName}] 회원의 상태가 {(targetStatus ? "활성" : "비활성")}(으)로 변경되었습니다.", Severity.Info);
                await LoadUsersAsync();
            }
            else
            {
                snackbar.Add("상태 변경 처리에 실패했습니다.", Severity.Warning);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error toggling status for user {UserId}", user.UserId);
            snackbar.Add($"상태 변경 중 예외가 발생했습니다: {ex.Message}", Severity.Error);
        }
    }
}
