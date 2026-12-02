namespace Kms.Server.Data.Entities;

public class TbDept
{
    public string DeptId { get; set; } = string.Empty;
    public string DeptNm { get; set; } = string.Empty;
    public string? UpperDeptId { get; set; }
    public int DeptLvl { get; set; } = 1;
    public int DispOrd { get; set; } = 1;
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;

    public virtual ICollection<TbUser> Users { get; set; } = new List<TbUser>();
}
