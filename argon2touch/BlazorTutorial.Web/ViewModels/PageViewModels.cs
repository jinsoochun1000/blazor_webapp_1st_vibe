using BlazorTutorial.Application.DTOs;
using BlazorTutorial.Application.Interfaces;
using BlazorTutorial.Web.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace BlazorTutorial.Web.ViewModels;

public sealed class DashboardViewModel(
    IDashboardService dashboardService,
    ILogger<DashboardViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public string? ErrorMessage { get; private set; }
    public DashboardSummaryDto Summary { get; private set; } = new();
    public List<MudBlazor.ChartSeries<double>> StatusChartSeries { get; private set; } = [];
    public string[] StatusChartLabels { get; } = ["정상 가동 (RUNNING)", "계획 점검 (MAINTENANCE)", "정지/장애 (STOPPED/FAULT)"];

    public async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Summary = await dashboardService.GetDashboardSummaryAsync();
            StatusChartSeries =
            [
                new MudBlazor.ChartSeries<double>
                {
                    Name = "설비 대수",
                    Data = new double[]
                    {
                        Summary.RunningAssets,
                        Summary.MaintenanceAssets,
                        Summary.FaultAssets
                    }
                }
            ];
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "DashboardViewModel 데이터 로드 실패");
            ErrorMessage = $"대시보드 데이터를 불러오는 중 오류가 발생했습니다: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public sealed class AssetManagementViewModel(
    IAssetService assetService,
    ILogger<AssetManagementViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public string? SearchKeyword { get; set; }
    public long? SelectedCategoryId { get; set; }
    public string? SelectedStatus { get; set; }

    public IReadOnlyList<AssetListItemDto> Assets { get; private set; } = [];
    public IReadOnlyList<AssetCategoryDto> Categories { get; private set; } = [];
    public IReadOnlyList<UserLookupDto> Users { get; private set; } = [];

    public async Task InitializeAsync()
    {
        IsLoading = true;
        try
        {
            Categories = await assetService.GetCategoriesAsync();
            Users = await assetService.GetUsersLookupAsync();
            Assets = await assetService.GetAssetsAsync(SearchKeyword, SelectedCategoryId, SelectedStatus);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "설비 목록 초기 로드 실패");
            throw;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task SearchAsync()
    {
        IsLoading = true;
        try
        {
            Assets = await assetService.GetAssetsAsync(SearchKeyword, SelectedCategoryId, SelectedStatus);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ResetFilterAsync()
    {
        SearchKeyword = null;
        SelectedCategoryId = null;
        SelectedStatus = null;
        await SearchAsync();
    }

    public async Task SaveAssetAsync(AssetUpsertDto dto, string actorName, long? actorId)
    {
        await assetService.SaveAssetAsync(dto, actorName, actorId);
        await SearchAsync();
    }

    public async Task DeleteAssetAsync(long assetId, string actorName, long? actorId)
    {
        await assetService.DeleteAssetAsync(assetId, actorName, actorId);
        await SearchAsync();
    }
}

public sealed class WorkOrderViewModel(
    IWorkOrderService workOrderService,
    IAssetService assetService,
    ILogger<WorkOrderViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public string? StatusFilter { get; set; }
    public string? PriorityFilter { get; set; }

    public IReadOnlyList<WorkOrderListItemDto> WorkOrders { get; private set; } = [];
    public IReadOnlyList<SparePartDto> SpareParts { get; private set; } = [];
    public IReadOnlyList<AssetListItemDto> Assets { get; private set; } = [];
    public IReadOnlyList<UserLookupDto> Users { get; private set; } = [];

    public async Task InitializeAsync()
    {
        IsLoading = true;
        try
        {
            WorkOrders = await workOrderService.GetWorkOrdersAsync(StatusFilter, PriorityFilter);
            SpareParts = await workOrderService.GetSparePartsAsync();
            Assets = await assetService.GetAssetsAsync();
            Users = await assetService.GetUsersLookupAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "작업 오더 초기 로드 실패");
            throw;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task FilterAsync()
    {
        IsLoading = true;
        try
        {
            WorkOrders = await workOrderService.GetWorkOrdersAsync(StatusFilter, PriorityFilter);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task SaveWorkOrderAsync(WorkOrderUpsertDto dto, string actorName, long? actorId)
    {
        await workOrderService.SaveWorkOrderAsync(dto, actorName, actorId);
        await FilterAsync();
    }

    public async Task ChangeStatusAsync(long workOrderId, string newStatus, string? notes, string actorName, long? actorId)
    {
        await workOrderService.UpdateWorkOrderStatusAsync(workOrderId, newStatus, notes, actorName, actorId);
        await FilterAsync();
    }
}

public sealed class TelemetryViewModel(
    ITelemetryService telemetryService,
    IAssetService assetService,
    IHubContext<FactoryHub> hubContext,
    ILogger<TelemetryViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public List<TelemetryItemDto> Telemetries { get; private set; } = [];
    public List<NotificationItemDto> Notifications { get; private set; } = [];
    public IReadOnlyList<AssetListItemDto> Assets { get; private set; } = [];

    public long SelectedAssetId { get; set; } = 1;
    public string SelectedSensorType { get; set; } = "TEMPERATURE";
    public decimal SimulatedValue { get; set; } = 68.5m;

    public async Task InitializeAsync()
    {
        IsLoading = true;
        try
        {
            Telemetries = (await telemetryService.GetRecentTelemetriesAsync(35)).ToList();
            Notifications = (await telemetryService.GetRecentNotificationsAsync(15)).ToList();
            Assets = await assetService.GetAssetsAsync();

            if (Assets.Count > 0 && SelectedAssetId == 0)
            {
                SelectedAssetId = Assets[0].AssetId;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "텔레메트리 초기 로드 오류");
            throw;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task<(TelemetryItemDto Telemetry, NotificationItemDto? Notification)> SimulateAndBroadcastAsync(
        string actorName,
        long? actorId)
    {
        var result = await telemetryService.RecordSimulatedTelemetryAsync(
            SelectedAssetId,
            SelectedSensorType,
            SimulatedValue,
            actorName,
            actorId);

        await hubContext.Clients.All.SendAsync("ReceiveTelemetry", result.Telemetry, result.AlertNotification);
        return result;
    }

    public async Task MarkReadAsync(long notificationId)
    {
        await telemetryService.MarkNotificationReadAsync(notificationId);
        var target = Notifications.FirstOrDefault(n => n.NotificationId == notificationId);
        if (target is not null)
        {
            target.IsRead = "Y";
        }
    }
}

public sealed class TutorialLabViewModel(IDashboardService dashboardService)
{
    public bool IsLoading { get; private set; }
    public IReadOnlyList<AuditLogItemDto> AuditLogs { get; private set; } = [];
    public int InteractiveCounter { get; private set; }
    public string TwoWayBoundText { get; set; } = "Blazor .NET 10 + MudBlazor + Oracle 21c 바이브코딩!";

    public void IncrementCounter(int step = 1) => InteractiveCounter += step;
    public void ResetCounter() => InteractiveCounter = 0;

    public async Task LoadAuditLogsAsync()
    {
        IsLoading = true;
        try
        {
            AuditLogs = await dashboardService.GetRecentAuditLogsAsync(25);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public sealed class UserListViewModel(
    IUserService userService,
    ILogger<UserListViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public string? ErrorMessage { get; private set; }
    public IReadOnlyList<SysUserListItemDto> Users { get; private set; } = [];

    public async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Users = await userService.GetSysUserListAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "사용자 목록 로드 중 오류 발생");
            ErrorMessage = $"사용자 목록을 불러오는 중 오류가 발생했습니다: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public sealed class BoardViewModel(
    IBoardService boardService,
    ILogger<BoardViewModel> logger)
{
    public bool IsLoading { get; private set; } = true;
    public string? ErrorMessage { get; private set; }
    public string? SearchKeyword { get; set; }
    public string? SelectedCategory { get; set; }

    public IReadOnlyList<BoardListItemDto> Boards { get; private set; } = [];
    public IReadOnlyList<string> Categories { get; private set; } = [];

    public BoardDetailDto? SelectedBoardDetail { get; private set; }
    public bool IsDetailLoading { get; private set; }

    public async Task InitializeAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Categories = await boardService.GetCategoriesAsync();
            Boards = await boardService.GetBoardsAsync(SearchKeyword, SelectedCategory);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BoardViewModel 초기화 로드 실패");
            ErrorMessage = $"게시판 데이터를 불러오는 중 오류가 발생했습니다: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task SearchAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Boards = await boardService.GetBoardsAsync(SearchKeyword, SelectedCategory);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BoardViewModel 게시판 검색 실패");
            ErrorMessage = $"게시판 검색 중 오류가 발생했습니다: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ResetFilterAsync()
    {
        SearchKeyword = null;
        SelectedCategory = null;
        await SearchAsync();
    }

    public async Task<BoardDetailDto?> LoadDetailAsync(long boardId, bool incrementView = true)
    {
        IsDetailLoading = true;
        try
        {
            SelectedBoardDetail = await boardService.GetBoardByIdAsync(boardId, incrementView);
            if (incrementView && SelectedBoardDetail != null)
            {
                // 로컬 목록에서도 조회수 즉시 반영
                var existing = Boards.FirstOrDefault(b => b.BoardId == boardId);
                if (existing != null)
                {
                    existing.ViewCount = SelectedBoardDetail.ViewCount;
                }
            }
            return SelectedBoardDetail;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BoardViewModel 게시글 상세 로드 실패 (ID: {BoardId})", boardId);
            throw;
        }
        finally
        {
            IsDetailLoading = false;
        }
    }

    public async Task<long> SaveAsync(BoardUpsertDto dto, string actorUserName, long? actorUserId)
    {
        try
        {
            var savedId = await boardService.SaveBoardAsync(dto, actorUserName, actorUserId);
            await SearchAsync();
            return savedId;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BoardViewModel 게시글 저장 실패");
            throw;
        }
    }

    public async Task DeleteAsync(long boardId, string actorUserName, long? actorUserId)
    {
        try
        {
            await boardService.DeleteBoardAsync(boardId, actorUserName, actorUserId);
            await SearchAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "BoardViewModel 게시글 삭제 실패 (ID: {BoardId})", boardId);
            throw;
        }
    }
}
