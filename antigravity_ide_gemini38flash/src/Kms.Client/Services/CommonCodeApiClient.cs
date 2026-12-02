using System.Net.Http.Json;
using Kms.Shared.Common;
using Kms.Shared.DTOs.CommonCode;
using Kms.Shared.DTOs.Kms;

namespace Kms.Client.Services;

public interface ICommonCodeApiClient
{
    Task<ApiResponse<PagedResult<CodeGroupDto>>> GetCodeGroupsAsync(CodeGroupQueryDto query);
    Task<ApiResponse<CodeGroupDto>> GetCodeGroupByIdAsync(string groupId);
    Task<ApiResponse<CodeGroupDto>> CreateCodeGroupAsync(CreateCodeGroupDto dto);
    Task<ApiResponse<CodeGroupDto>> UpdateCodeGroupAsync(string groupId, UpdateCodeGroupDto dto);
    Task<ApiResponse> DeleteCodeGroupAsync(string groupId);

    Task<ApiResponse<List<CodeDetailDto>>> GetCodeDetailsAsync(CodeDetailQueryDto query);
    Task<ApiResponse<CodeDetailDto>> GetCodeDetailAsync(string groupId, string code);
    Task<ApiResponse<CodeDetailDto>> CreateCodeDetailAsync(CreateCodeDetailDto dto);
    Task<ApiResponse<CodeDetailDto>> UpdateCodeDetailAsync(string groupId, string code, UpdateCodeDetailDto dto);
    Task<ApiResponse> DeleteCodeDetailAsync(string groupId, string code);

    Task<List<CodeDetailDto>> GetLookupCodesAsync(string groupId);
    Task<List<KmsArticleDto>> GetArticlesAsync(string? category = null, string? search = null);
}

public class CommonCodeApiClient : ICommonCodeApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CommonCodeApiClient> _logger;

    public CommonCodeApiClient(HttpClient http, ILogger<CommonCodeApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<CodeGroupDto>>> GetCodeGroupsAsync(CodeGroupQueryDto query)
    {
        try
        {
            var url = $"api/common-codes/groups?searchKeyword={Uri.EscapeDataString(query.SearchKeyword ?? "")}&useYn={Uri.EscapeDataString(query.UseYn ?? "")}&pageIndex={query.PageIndex}&pageSize={query.PageSize}";
            var res = await _http.GetFromJsonAsync<ApiResponse<PagedResult<CodeGroupDto>>>(url);
            return res ?? ApiResponse<PagedResult<CodeGroupDto>>.Fail("응답 데이터가 없습니다.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetCodeGroupsAsync 오류");
            return ApiResponse<PagedResult<CodeGroupDto>>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeGroupDto>> GetCodeGroupByIdAsync(string groupId)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<ApiResponse<CodeGroupDto>>($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}");
            return res ?? ApiResponse<CodeGroupDto>.Fail("데이터를 찾을 수 없습니다.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetCodeGroupByIdAsync 오류");
            return ApiResponse<CodeGroupDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeGroupDto>> CreateCodeGroupAsync(CreateCodeGroupDto dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/common-codes/groups", dto);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<CodeGroupDto>>();
            return res ?? ApiResponse<CodeGroupDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateCodeGroupAsync 오류");
            return ApiResponse<CodeGroupDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeGroupDto>> UpdateCodeGroupAsync(string groupId, UpdateCodeGroupDto dto)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}", dto);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<CodeGroupDto>>();
            return res ?? ApiResponse<CodeGroupDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateCodeGroupAsync 오류");
            return ApiResponse<CodeGroupDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse> DeleteCodeGroupAsync(string groupId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}");
            var res = await response.Content.ReadFromJsonAsync<ApiResponse>();
            return res ?? ApiResponse.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteCodeGroupAsync 오류");
            return ApiResponse.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<List<CodeDetailDto>>> GetCodeDetailsAsync(CodeDetailQueryDto query)
    {
        try
        {
            var url = $"api/common-codes/details?groupId={Uri.EscapeDataString(query.GroupId ?? "")}&searchKeyword={Uri.EscapeDataString(query.SearchKeyword ?? "")}&useYn={Uri.EscapeDataString(query.UseYn ?? "")}";
            var res = await _http.GetFromJsonAsync<ApiResponse<List<CodeDetailDto>>>(url);
            return res ?? ApiResponse<List<CodeDetailDto>>.Fail("응답 데이터가 없습니다.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetCodeDetailsAsync 오류");
            return ApiResponse<List<CodeDetailDto>>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeDetailDto>> GetCodeDetailAsync(string groupId, string code)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<ApiResponse<CodeDetailDto>>($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}/details/{Uri.EscapeDataString(code)}");
            return res ?? ApiResponse<CodeDetailDto>.Fail("데이터를 찾을 수 없습니다.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetCodeDetailAsync 오류");
            return ApiResponse<CodeDetailDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeDetailDto>> CreateCodeDetailAsync(CreateCodeDetailDto dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/common-codes/details", dto);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<CodeDetailDto>>();
            return res ?? ApiResponse<CodeDetailDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateCodeDetailAsync 오류");
            return ApiResponse<CodeDetailDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CodeDetailDto>> UpdateCodeDetailAsync(string groupId, string code, UpdateCodeDetailDto dto)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}/details/{Uri.EscapeDataString(code)}", dto);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<CodeDetailDto>>();
            return res ?? ApiResponse<CodeDetailDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateCodeDetailAsync 오류");
            return ApiResponse<CodeDetailDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse> DeleteCodeDetailAsync(string groupId, string code)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/common-codes/groups/{Uri.EscapeDataString(groupId)}/details/{Uri.EscapeDataString(code)}");
            var res = await response.Content.ReadFromJsonAsync<ApiResponse>();
            return res ?? ApiResponse.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteCodeDetailAsync 오류");
            return ApiResponse.Fail(ex.Message);
        }
    }

    public async Task<List<CodeDetailDto>> GetLookupCodesAsync(string groupId)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<ApiResponse<List<CodeDetailDto>>>($"api/common-codes/lookup/{Uri.EscapeDataString(groupId)}");
            return res?.Data ?? new List<CodeDetailDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetLookupCodesAsync 오류");
            return new List<CodeDetailDto>();
        }
    }

    public async Task<List<KmsArticleDto>> GetArticlesAsync(string? category = null, string? search = null)
    {
        try
        {
            var url = $"api/kms-articles?category={Uri.EscapeDataString(category ?? "")}&search={Uri.EscapeDataString(search ?? "")}";
            var res = await _http.GetFromJsonAsync<ApiResponse<List<KmsArticleDto>>>(url);
            return res?.Data ?? new List<KmsArticleDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetArticlesAsync 오류");
            return new List<KmsArticleDto>();
        }
    }
}
