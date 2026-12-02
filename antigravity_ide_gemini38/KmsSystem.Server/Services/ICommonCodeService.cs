using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Services;

public interface ICommonCodeService
{
    // 코드 그룹 CRUD
    Task<List<CommonGroupDto>> GetGroupsAsync(string? searchKeyword = null);
    Task<CommonGroupDto?> GetGroupAsync(string grpCd);
    Task<CommonGroupDto> CreateGroupAsync(CommonGroupSaveDto dto, string userId);
    Task<CommonGroupDto> UpdateGroupAsync(string grpCd, CommonGroupSaveDto dto, string userId);
    Task<bool> DeleteGroupAsync(string grpCd);

    // 상세 코드 CRUD
    Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? searchKeyword = null);
    Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId);
    Task<CommonCodeDto> CreateCodeAsync(CommonCodeSaveDto dto, string userId);
    Task<CommonCodeDto> UpdateCodeAsync(string grpCd, string cdId, CommonCodeSaveDto dto, string userId);
    Task<bool> DeleteCodeAsync(string grpCd, string cdId);
}
