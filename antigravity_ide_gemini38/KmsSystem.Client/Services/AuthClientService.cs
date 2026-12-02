using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using KmsSystem.Shared.Models;

namespace KmsSystem.Client.Services;

public class AuthClientService : IAuthClientService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private const string UserStorageKey = "kms_current_user";

    public UserDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;
    public event Action? OnChange;

    public AuthClientService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<bool> InitializeAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", UserStorageKey);
            if (!string.IsNullOrWhiteSpace(json))
            {
                CurrentUser = JsonSerializer.Deserialize<UserDto>(json);
                NotifyStateChanged();
                return true;
            }
        }
        catch
        {
            // 초기화 실패 시 무시
        }
        return false;
    }

    public async Task<LoginResponseDto> LoginAsync(string userId, string password)
    {
        try
        {
            var req = new LoginRequestDto { UserId = userId, Password = password };
            var response = await _http.PostAsJsonAsync("api/auth/login", req);

            if (!response.IsSuccessStatusCode)
            {
                return new LoginResponseDto
                {
                    IsSuccess = false,
                    Message = $"서버 응답 오류 (HTTP {response.StatusCode})"
                };
            }

            var apiResult = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();
            if (apiResult == null || !apiResult.Success || apiResult.Data == null)
            {
                return new LoginResponseDto
                {
                    IsSuccess = false,
                    Message = apiResult?.Message ?? "로그인에 실패했습니다."
                };
            }

            var result = apiResult.Data;
            if (result.IsSuccess && result.User != null)
            {
                CurrentUser = result.User;
                try
                {
                    var json = JsonSerializer.Serialize(CurrentUser);
                    await _js.InvokeVoidAsync("localStorage.setItem", UserStorageKey, json);
                }
                catch { }

                NotifyStateChanged();
            }

            return result;
        }
        catch (Exception ex)
        {
            return new LoginResponseDto
            {
                IsSuccess = false,
                Message = $"로그인 통신 오류 ({_http.BaseAddress}): 백엔드 Web API 서버가 실행 중인지 확인하세요. ({ex.Message})"
            };
        }
    }

    public async Task LogoutAsync()
    {
        CurrentUser = null;
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", UserStorageKey);
        }
        catch { }

        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
