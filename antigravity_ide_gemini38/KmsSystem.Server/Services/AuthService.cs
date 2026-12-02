using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using KmsSystem.Server.Data.Context;
using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Services;

public class AuthService : IAuthService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<AuthService> _logger;

    public AuthService(KmsDbContext context, ILogger<AuthService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new LoginResponseDto { IsSuccess = false, Message = "아이디와 비밀번호를 모두 입력해 주세요." };
        }

        var normalizedUserId = request.UserId.Trim();
        var user = await _context.Users
            .Include(u => u.Dept)
            .FirstOrDefaultAsync(u => u.UserId.ToUpper() == normalizedUserId.ToUpper());

        if (user == null)
        {
            return new LoginResponseDto { IsSuccess = false, Message = "존재하지 않는 사용자 계정입니다." };
        }

        if (user.UseYn != "Y")
        {
            return new LoginResponseDto { IsSuccess = false, Message = "현재 비활성화된 계정입니다. 관리자에게 문의하세요." };
        }

        if (user.StatusCd == "LOCKED")
        {
            return new LoginResponseDto { IsSuccess = false, Message = "계정이 잠금 상태입니다. 관리자에게 문의하세요." };
        }

        // 비밀번호 검증 (SHA256 해시 일치)
        bool isPasswordValid = VerifyPassword(request.Password, user.UserPwd, user.UserId);

        if (!isPasswordValid)
        {
            return new LoginResponseDto { IsSuccess = false, Message = "비밀번호가 일치하지 않습니다." };
        }

        // 최근 로그인 일시 갱신
        user.LastLoginDt = DateTime.Now;
        await _context.SaveChangesAsync();

        var userDto = new UserDto
        {
            UserId = user.UserId,
            UserNm = user.UserNm,
            Email = user.Email,
            Phone = user.Phone,
            DeptId = user.DeptId,
            DeptNm = user.Dept?.DeptNm ?? user.DeptId,
            Position = user.Position,
            RoleCd = user.RoleCd,
            StatusCd = user.StatusCd,
            ProfileImgUrl = user.ProfileImgUrl,
            LastLoginDt = user.LastLoginDt
        };

        return new LoginResponseDto
        {
            IsSuccess = true,
            Message = "로그인에 성공했습니다.",
            User = userDto,
            Token = Guid.NewGuid().ToString("N") // 세션 토큰
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(string userId)
    {
        var user = await _context.Users
            .Include(u => u.Dept)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId.ToUpper() == userId.ToUpper());

        if (user == null) return null;

        return new UserDto
        {
            UserId = user.UserId,
            UserNm = user.UserNm,
            Email = user.Email,
            Phone = user.Phone,
            DeptId = user.DeptId,
            DeptNm = user.Dept?.DeptNm ?? user.DeptId,
            Position = user.Position,
            RoleCd = user.RoleCd,
            StatusCd = user.StatusCd,
            ProfileImgUrl = user.ProfileImgUrl,
            LastLoginDt = user.LastLoginDt
        };
    }

    private static bool VerifyPassword(string inputPassword, string storedHash, string userId)
    {
        // 저장된 SHA-256 해시와 일치하는 경우에만 인증 (평문 비교 및 하드코딩된 우회 비밀번호 제거)
        string computedHash = ComputeSha256(inputPassword);
        return string.Equals(computedHash, storedHash, StringComparison.OrdinalIgnoreCase);
    }

    private static string ComputeSha256(string rawData)
    {
        using var sha256 = SHA256.Create();
        byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        var builder = new StringBuilder();
        foreach (byte b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return builder.ToString();
    }
}
