using Kms.Server.Data;
using Kms.Shared.Common;
using Kms.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly KmsDbContext _context;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    public AuthController(KmsDbContext context, ILogger<AuthController> logger, IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(ApiResponse.Fail("아이디와 비밀번호를 모두 입력해주세요."));
        }

        var uid = request.UserId.Trim().ToLower();
        var pwd = request.Password.Trim();

        // 로그인 계정은 소스가 아닌 구성(User Secrets / 환경변수)의 "AuthAccounts" 섹션에서 읽는다.
        // 비밀번호는 SHA-256 해시(소문자 hex)로만 저장한다.
        var accounts = _configuration.GetSection("AuthAccounts").Get<List<AuthAccountOptions>>() ?? [];
        var account = accounts.FirstOrDefault(a => string.Equals(a.UserId, uid, StringComparison.OrdinalIgnoreCase));

        if (account is null || !VerifyPassword(pwd, account.PasswordHash))
        {
            return BadRequest(ApiResponse.Fail("아이디 또는 비밀번호가 일치하지 않습니다."));
        }

        var matchedRole = account.Role;
        var userName = account.UserName;
        var department = account.Department;

        // 오라클 공통코드 `USER_ROLE`에서 역할 명칭 조회
        var roleCode = await _context.SysCodeDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.GroupId == "USER_ROLE" && d.Code == matchedRole);

        var roleName = roleCode?.CodeName ?? matchedRole;

        var responseDto = new LoginResponseDto
        {
            UserId = uid,
            UserName = userName,
            Role = matchedRole,
            RoleName = roleName,
            Department = department,
            Token = Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddHours(request.RememberMe ? 72 : 8)
        };

        _logger.LogInformation("사용자 로그인 성공: {UserId} ({UserName}, {Role})", uid, userName, matchedRole);

        return Ok(ApiResponse<LoginResponseDto>.Ok(responseDto, $"{userName}님, KMS 시스템에 환영합니다."));
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetUserRoles()
    {
        var roles = await _context.SysCodeDetails
            .AsNoTracking()
            .Where(d => d.GroupId == "USER_ROLE" && d.UseYn == "Y")
            .OrderBy(d => d.SortOrder)
            .ToListAsync();

        return Ok(ApiResponse<object>.Ok(roles));
    }

    private static bool VerifyPassword(string password, string? storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash)) return false;

        var inputHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(inputHash),
            Encoding.ASCII.GetBytes(storedHash.Trim().ToLowerInvariant()));
    }

    private sealed class AuthAccountOptions
    {
        public string UserId { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "USER";
        public string UserName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}
