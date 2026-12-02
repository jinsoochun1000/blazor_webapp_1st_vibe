using Microsoft.AspNetCore.Mvc;
using KmsSystem.Server.Services;
using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// 사용자 로그인 인증
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<LoginResponseDto>.Fail(errors));
        }

        try
        {
            var result = await _authService.LoginAsync(request);
            if (!result.IsSuccess)
            {
                return Ok(ApiResponse<LoginResponseDto>.Fail(result.Message));
            }

            return Ok(ApiResponse<LoginResponseDto>.Ok(result, "로그인되었습니다."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "로그인 처리 중 오류 발생");
            return StatusCode(500, ApiResponse<LoginResponseDto>.Fail($"서버 오류가 발생했습니다: {ex.Message}"));
        }
    }

    /// <summary>
    /// 사용자 정보 조회
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(string userId)
    {
        try
        {
            var user = await _authService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound(ApiResponse<UserDto>.Fail("사용자를 찾을 수 없습니다."));
            }

            return Ok(ApiResponse<UserDto>.Ok(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "사용자 조회 중 오류 발생: {UserId}", userId);
            return StatusCode(500, ApiResponse<UserDto>.Fail($"서버 오류: {ex.Message}"));
        }
    }
}
