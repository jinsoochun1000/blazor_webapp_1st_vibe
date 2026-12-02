using System.Net.Http.Json;
using Kms.Shared.Models;

namespace Kms.Client.Services;

public interface IAuthClientService
{
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
}

public class AuthClientService : IAuthClientService
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public AuthClientService(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var targetUrl = "api/auth/login";
            var response = await _http.PostAsJsonAsync(targetUrl, request);

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorResult = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>();
                    if (errorResult != null && !string.IsNullOrEmpty(errorResult.Message))
                    {
                        return errorResult;
                    }
                }
                catch
                {
                    // Body is not JSON
                }

                return ApiResponse<LoginResponse>.Fail($"로그인 실패 (HTTP {(int)response.StatusCode}: {response.ReasonPhrase})");
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>();
            if (result != null && result.Success && result.Data != null)
            {
                var profile = result.Data.ToUserProfile();
                await _authState.LoginAsync(profile, result.Data.Token);
                return result;
            }

            return result ?? ApiResponse<LoginResponse>.Fail("로그인 응답을 수신하지 못했습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<LoginResponse>.Fail($"서버 통신 장애: 백엔드 API 서버(포트 5000)가 정상 실행 중인지 확인하세요. ({ex.Message})");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponse>.Fail($"통신 오류: {ex.Message}");
        }
    }
}
