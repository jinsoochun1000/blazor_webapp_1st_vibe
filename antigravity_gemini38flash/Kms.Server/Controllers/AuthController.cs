using Microsoft.AspNetCore.Mvc;
using Kms.Server.Services;
using Kms.Shared.Models;

namespace Kms.Server.Controllers;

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

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<LoginResponse>.Fail("아이디와 비밀번호를 올바르게 입력하세요."));
        }

        var result = await _authService.LoginAsync(request, cancellationToken);
        if (!result.Success)
        {
            return BadRequest(ApiResponse<LoginResponse>.Fail(result.Message ?? "로그인에 실패하였습니다."));
        }

        return Ok(ApiResponse<LoginResponse>.Ok(result, result.Message));
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetUserProfile(string userId, CancellationToken cancellationToken)
    {
        var profile = await _authService.GetUserProfileAsync(userId, cancellationToken);
        if (profile == null)
        {
            return NotFound(ApiResponse<UserProfileDto>.Fail("사용자를 찾을 수 없습니다."));
        }

        return Ok(ApiResponse<UserProfileDto>.Ok(profile));
    }
}
