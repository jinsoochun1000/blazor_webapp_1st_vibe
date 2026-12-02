using System.Net.Http.Json;
using Kms.Shared.Models;

namespace Kms.Client.Services;

public interface IKmsDocClientService
{
    Task<List<KmsDocSummaryDto>> GetDocumentsAsync(long? catId = null, string? docTypeCd = null, string? search = null);
    Task<KmsDocDetailDto?> GetDocumentByIdAsync(long id);
    Task<List<KmsCategoryDto>> GetCategoriesAsync();
}

public class KmsDocClientService : IKmsDocClientService
{
    private readonly HttpClient _http;

    public KmsDocClientService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<KmsDocSummaryDto>> GetDocumentsAsync(long? catId = null, string? docTypeCd = null, string? search = null)
    {
        try
        {
            var queryParams = new List<string>();
            if (catId.HasValue && catId.Value > 0) queryParams.Add($"catId={catId.Value}");
            if (!string.IsNullOrWhiteSpace(docTypeCd)) queryParams.Add($"docTypeCd={Uri.EscapeDataString(docTypeCd)}");
            if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");

            var url = "api/kms/documents" + (queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "");
            var response = await _http.GetFromJsonAsync<ApiResponse<List<KmsDocSummaryDto>>>(url);
            return response?.Data ?? new List<KmsDocSummaryDto>();
        }
        catch
        {
            return new List<KmsDocSummaryDto>();
        }
    }

    public async Task<KmsDocDetailDto?> GetDocumentByIdAsync(long id)
    {
        try
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<KmsDocDetailDto>>($"api/kms/documents/{id}");
            return response?.Data;
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<KmsCategoryDto>> GetCategoriesAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<ApiResponse<List<KmsCategoryDto>>>("api/kms/categories");
            return response?.Data ?? new List<KmsCategoryDto>();
        }
        catch
        {
            return new List<KmsCategoryDto>();
        }
    }
}
