using KmsSystem.Shared.Models;

namespace KmsSystem.Client.Services;

public interface ICommonCodeClientService
{
    // 그룹 코드
    Task<List<CommonGroupDto>> GetGroupsAsync(string? keyword = null);
    Task<CommonGroupDto?> GetGroupAsync(string grpCd);
    Task<ApiResponse<CommonGroupDto>> CreateGroupAsync(CommonGroupSaveDto dto);
    Task<ApiResponse<CommonGroupDto>> UpdateGroupAsync(string grpCd, CommonGroupSaveDto dto);
    Task<ApiResponse<bool>> DeleteGroupAsync(string grpCd);

    // 상세 코드
    Task<List<CommonCodeDto>> GetCodesAsync(string grpCd, string? keyword = null);
    Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId);
    Task<ApiResponse<CommonCodeDto>> CreateCodeAsync(CommonCodeSaveDto dto);
    Task<ApiResponse<CommonCodeDto>> UpdateCodeAsync(string grpCd, string cdId, CommonCodeSaveDto dto);
    Task<ApiResponse<bool>> DeleteCodeAsync(string grpCd, string cdId);
}
