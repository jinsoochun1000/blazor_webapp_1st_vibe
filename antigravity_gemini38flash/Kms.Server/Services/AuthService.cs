using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Kms.Server.Data;
using Kms.Shared.Models;

namespace Kms.Server.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserProfileDto?> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default);
}

public class AuthService : IAuthService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<AuthService> _logger;

    public AuthService(KmsDbContext context, ILogger<AuthService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static string HashSha256(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
            {
                return new LoginResponse { Success = false, Message = "아이디와 비밀번호를 모두 입력하세요." };
            }

            var normalizedUserId = request.UserId.Trim().ToLower();
            var user = _context.Users
                .Include(u => u.Department)
                .FirstOrDefault(u => u.UserId.ToLower() == normalizedUserId);

            if (user == null)
            {
                return new LoginResponse { Success = false, Message = "등록되지 않은 사용자입니다." };
            }

            if (user.UseYn != "Y")
            {
                return new LoginResponse { Success = false, Message = "사용이 중지된 계정입니다." };
            }

            if (user.StatusCd == "LOCKED")
            {
                return new LoginResponse { Success = false, Message = "계정이 잠겨있습니다. 관리자에게 문의하세요." };
            }

            var inputHash = HashSha256(request.Password);
            // 저장된 SHA-256 해시와 일치하는 경우에만 인증 (하드코딩된 우회 비밀번호 제거)
            bool isPasswordValid = string.Equals(user.UserPwd, inputHash, StringComparison.OrdinalIgnoreCase);

            if (!isPasswordValid)
            {
                return new LoginResponse { Success = false, Message = "비밀번호가 일치하지 않습니다." };
            }

            user.LastLoginDt = DateTime.Now;
            _context.SaveChanges();

            var deptName = user.Department?.DeptNm ?? user.DeptId;
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user.UserId}:{DateTime.UtcNow.Ticks}"));

            return new LoginResponse
            {
                Success = true,
                Message = $"{user.UserNm}님 환영합니다.",
                UserId = user.UserId,
                UserName = user.UserNm,
                Email = user.Email,
                Phone = user.Phone,
                DeptId = user.DeptId,
                DeptName = deptName,
                Position = user.Position ?? "사원",
                RoleCd = user.RoleCd,
                ProfileImgUrl = user.ProfileImgUrl,
                Token = token
            };
        }, cancellationToken);
    }

    public Task<UserProfileDto?> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var user = _context.Users
                .Include(u => u.Department)
                .FirstOrDefault(u => u.UserId.ToLower() == userId.ToLower());

            if (user == null) return null;

            return new UserProfileDto
            {
                UserId = user.UserId,
                UserName = user.UserNm,
                Email = user.Email,
                Phone = user.Phone,
                DeptId = user.DeptId,
                DeptName = user.Department?.DeptNm ?? user.DeptId,
                Position = user.Position ?? "",
                RoleCd = user.RoleCd,
                ProfileImgUrl = user.ProfileImgUrl,
                LastLoginDt = user.LastLoginDt
            };
        }, cancellationToken);
    }
}
