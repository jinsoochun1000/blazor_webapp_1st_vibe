using Kms.Shared.Common;
using Kms.Shared.DTOs.CommonCode;

namespace Kms.Server.Services;

public interface ICommonCodeService
{
    // 코드 그룹
    Task<PagedResult<CodeGroupDto>> GetCodeGroupsAsync(CodeGroupQueryDto query);
    Task<CodeGroupDto?> GetCodeGroupByIdAsync(string groupId);
    Task<ApiResponse<CodeGroupDto>> CreateCodeGroupAsync(CreateCodeGroupDto dto, string userId = "SYSTEM");
    Task<ApiResponse<CodeGroupDto>> UpdateCodeGroupAsync(string groupId, UpdateCodeGroupDto dto, string userId = "SYSTEM");
    Task<ApiResponse> DeleteCodeGroupAsync(string groupId);

    // 상세 코드
    Task<List<CodeDetailDto>> GetCodeDetailsAsync(CodeDetailQueryDto query);
    Task<CodeDetailDto?> GetCodeDetailAsync(string groupId, string code);
    Task<ApiResponse<CodeDetailDto>> CreateCodeDetailAsync(CreateCodeDetailDto dto, string userId = "SYSTEM");
    Task<ApiResponse<CodeDetailDto>> UpdateCodeDetailAsync(string groupId, string code, UpdateCodeDetailDto dto, string userId = "SYSTEM");
    Task<ApiResponse> DeleteCodeDetailAsync(string groupId, string code);

    // 룩업용 (Blazor 컴포넌트 드롭다운)
    Task<List<CodeDetailDto>> GetLookupCodesAsync(string groupId);
}
