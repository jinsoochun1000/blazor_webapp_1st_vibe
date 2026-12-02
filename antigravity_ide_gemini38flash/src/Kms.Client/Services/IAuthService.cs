using System.Net.Http.Json;
using Kms.Shared.Common;
using Kms.Shared.DTOs.Auth;

namespace Kms.Client.Services;

public interface IAuthService
{
    UserInfoDto? CurrentUser { get; }
    bool IsAuthenticated { get; }
    event Action? OnChange;

    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task LogoutAsync();
}

public class AuthService : IAuthService
{
    private readonly HttpClient _http;
    private readonly ILogger<AuthService> _logger;

    public UserInfoDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;
    public event Action? OnChange;

    public AuthService(HttpClient http, ILogger<AuthService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();

            if (result != null && result.Success && result.Data != null)
            {
                CurrentUser = new UserInfoDto
                {
                    UserId = result.Data.UserId,
                    UserName = result.Data.UserName,
                    Role = result.Data.Role,
                    RoleName = result.Data.RoleName,
                    Department = result.Data.Department
                };
                NotifyStateChanged();
                return result;
            }

            return result ?? ApiResponse<LoginResponseDto>.Fail("로그인 처리에 실패했습니다.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "로그인 요청 중 오류 발생");
            return ApiResponse<LoginResponseDto>.Fail($"서버 통신 오류: {ex.Message}");
        }
    }

    public Task LogoutAsync()
    {
        CurrentUser = null;
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
