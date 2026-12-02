namespace Kms.Server.Data.Entities;

public class TbUser
{
    public string UserId { get; set; } = string.Empty;
    public string UserNm { get; set; } = string.Empty;
    public string UserPwd { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string DeptId { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string RoleCd { get; set; } = string.Empty;
    public string StatusCd { get; set; } = "ACTIVE";
    public string? ProfileImgUrl { get; set; }
    public DateTime? LastLoginDt { get; set; }
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public virtual TbDept? Department { get; set; }
}
