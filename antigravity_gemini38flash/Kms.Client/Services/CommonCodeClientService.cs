using System.Net.Http.Json;
using Kms.Shared.Models;

namespace Kms.Client.Services;

public interface ICommonCodeClientService
{
    Task<List<CommonGroupDto>> GetGroupsAsync(string? search = null);
    Task<CommonGroupDto?> GetGroupByCodeAsync(string grpCd);
    Task<ApiResponse<CommonGroupDto>> CreateGroupAsync(CreateCommonGroupDto dto);
    Task<ApiResponse<CommonGroupDto>> UpdateGroupAsync(string grpCd, UpdateCommonGroupDto dto);
    Task<ApiResponse<bool>> DeleteGroupAsync(string grpCd);

    Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? search = null);
    Task<List<CommonCodeDto>> GetAllCodesAsync(string? search = null);
    Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId);
    Task<ApiResponse<CommonCodeDto>> CreateCodeAsync(CreateCommonCodeDto dto);
    Task<ApiResponse<CommonCodeDto>> UpdateCodeAsync(string grpCd, string cdId, UpdateCommonCodeDto dto);
    Task<ApiResponse<bool>> DeleteCodeAsync(string grpCd, string cdId);
}

public class CommonCodeClientService : ICommonCodeClientService
{
    private readonly HttpClient _http;

    public CommonCodeClientService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<CommonGroupDto>> GetGroupsAsync(string? search = null)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(search)
                ? "api/commoncode/groups"
                : $"api/commoncode/groups?search={Uri.EscapeDataString(search)}";

            var response = await _http.GetFromJsonAsync<ApiResponse<List<CommonGroupDto>>>(url);
            return response?.Data ?? new List<CommonGroupDto>();
        }
        catch
        {
            return new List<CommonGroupDto>();
        }
    }

    public async Task<CommonGroupDto?> GetGroupByCodeAsync(string grpCd)
    {
        try
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<CommonGroupDto>>($"api/commoncode/groups/{grpCd}");
            return response?.Data;
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<CommonGroupDto>> CreateGroupAsync(CreateCommonGroupDto dto)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/commoncode/groups", dto);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonGroupDto>>();
            return result ?? ApiResponse<CommonGroupDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonGroupDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CommonGroupDto>> UpdateGroupAsync(string grpCd, UpdateCommonGroupDto dto)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/commoncode/groups/{grpCd}", dto);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonGroupDto>>();
            return result ?? ApiResponse<CommonGroupDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonGroupDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<bool>> DeleteGroupAsync(string grpCd)
    {
        try
        {
            var res = await _http.DeleteAsync($"api/commoncode/groups/{grpCd}");
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
            return result ?? ApiResponse<bool>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.Fail(ex.Message);
        }
    }

    public async Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? search = null)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(search)
                ? $"api/commoncode/codes/{grpCd}"
                : $"api/commoncode/codes/{grpCd}?search={Uri.EscapeDataString(search)}";

            var response = await _http.GetFromJsonAsync<ApiResponse<List<CommonCodeDto>>>(url);
            return response?.Data ?? new List<CommonCodeDto>();
        }
        catch
        {
            return new List<CommonCodeDto>();
        }
    }

    public async Task<List<CommonCodeDto>> GetAllCodesAsync(string? search = null)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(search)
                ? "api/commoncode/codes"
                : $"api/commoncode/codes?search={Uri.EscapeDataString(search)}";

            var response = await _http.GetFromJsonAsync<ApiResponse<List<CommonCodeDto>>>(url);
            return response?.Data ?? new List<CommonCodeDto>();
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
            var response = await _http.GetFromJsonAsync<ApiResponse<CommonCodeDto>>($"api/commoncode/codes/{grpCd}/{cdId}");
            return response?.Data;
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<CommonCodeDto>> CreateCodeAsync(CreateCommonCodeDto dto)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/commoncode/codes", dto);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonCodeDto>>();
            return result ?? ApiResponse<CommonCodeDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonCodeDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<CommonCodeDto>> UpdateCodeAsync(string grpCd, string cdId, UpdateCommonCodeDto dto)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/commoncode/codes/{grpCd}/{cdId}", dto);
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<CommonCodeDto>>();
            return result ?? ApiResponse<CommonCodeDto>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<CommonCodeDto>.Fail(ex.Message);
        }
    }

    public async Task<ApiResponse<bool>> DeleteCodeAsync(string grpCd, string cdId)
    {
        try
        {
            var res = await _http.DeleteAsync($"api/commoncode/codes/{grpCd}/{cdId}");
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
            return result ?? ApiResponse<bool>.Fail("서버 응답 오류");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.Fail(ex.Message);
        }
    }
}
