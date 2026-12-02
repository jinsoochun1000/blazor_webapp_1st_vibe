using System.Net.Http.Json;
using KmsSystem.Shared.Models;

namespace KmsSystem.Client.Services;

public class CommonCodeClientService : ICommonCodeClientService
{
    private readonly HttpClient _http;
    private readonly IAuthClientService _authService;

    public CommonCodeClientService(HttpClient http, IAuthClientService authService)
    {
        _http = http;
        _authService = authService;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string uri, object? content = null)
    {
        var request = new HttpRequestMessage(method, uri);
        if (_authService.CurrentUser != null)
        {
            request.Headers.Add("X-User-Id", _authService.CurrentUser.UserId);
        }
        if (content != null)
        {
            request.Content = JsonContent.Create(content);
        }
        return request;
    }

    #region 그룹 코드

    public async Task<List<CommonGroupDto>> GetGroupsAsync(string? keyword = null)
    {
        try
        {
            var uri = string.IsNullOrWhiteSpace(keyword)
                ? "api/common-code/groups"
                : $"api/common-code/groups?searchKeyword={Uri.EscapeDataString(keyword)}";

            var res = await _http.GetFromJsonAsync<ApiResponse<List<CommonGroupDto>>>(uri);
            return res?.Data ?? new List<CommonGroupDto>();
        }
        catch
        {
            return new List<CommonGroupDto>();
        }
    }

    public async Task<CommonGroupDto?> GetGroupAsync(string grpCd)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<ApiResponse<CommonGroupDto>>($"api/common-code/groups/{Uri.EscapeDataString(grpCd)}");
            return res?.Data;
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<CommonGroupDto>> CreateGroupAsync(CommonGroupSaveDto dto)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Post, "api/common-code/groups", dto);
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonGroupDto>>();
            return result ?? ApiResponse<CommonGroupDto>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonGroupDto>.Fail($"통신 오류: {ex.Message}");
        }
    }

    public async Task<ApiResponse<CommonGroupDto>> UpdateGroupAsync(string grpCd, CommonGroupSaveDto dto)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Put, $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}", dto);
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonGroupDto>>();
            return result ?? ApiResponse<CommonGroupDto>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonGroupDto>.Fail($"통신 오류: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeleteGroupAsync(string grpCd)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Delete, $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}");
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
            return result ?? ApiResponse<bool>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.Fail($"통신 오류: {ex.Message}");
        }
    }

    #endregion

    #region 상세 코드

    public async Task<List<CommonCodeDto>> GetCodesAsync(string grpCd, string? keyword = null)
    {
        try
        {
            var uri = string.IsNullOrWhiteSpace(keyword)
                ? $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}/codes"
                : $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}/codes?searchKeyword={Uri.EscapeDataString(keyword)}";

            var res = await _http.GetFromJsonAsync<ApiResponse<List<CommonCodeDto>>>(uri);
            return res?.Data ?? new List<CommonCodeDto>();
        }
        catch
        {
            return new List<CommonCodeDto>();
        }
    }

    public async Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<ApiResponse<CommonCodeDto>>($"api/common-code/groups/{Uri.EscapeDataString(grpCd)}/codes/{Uri.EscapeDataString(cdId)}");
            return res?.Data;
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<CommonCodeDto>> CreateCodeAsync(CommonCodeSaveDto dto)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Post, $"api/common-code/groups/{Uri.EscapeDataString(dto.GrpCd)}/codes", dto);
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonCodeDto>>();
            return result ?? ApiResponse<CommonCodeDto>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonCodeDto>.Fail($"통신 오류: {ex.Message}");
        }
    }

    public async Task<ApiResponse<CommonCodeDto>> UpdateCodeAsync(string grpCd, string cdId, CommonCodeSaveDto dto)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Put, $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}/codes/{Uri.EscapeDataString(cdId)}", dto);
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonCodeDto>>();
            return result ?? ApiResponse<CommonCodeDto>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonCodeDto>.Fail($"통신 오류: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeleteCodeAsync(string grpCd, string cdId)
    {
        try
        {
            using var req = CreateRequest(HttpMethod.Delete, $"api/common-code/groups/{Uri.EscapeDataString(grpCd)}/codes/{Uri.EscapeDataString(cdId)}");
            using var res = await _http.SendAsync(req);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
            return result ?? ApiResponse<bool>.Fail("응답을 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.Fail($"통신 오류: {ex.Message}");
        }
    }

    #endregion
}
