namespace Kms.Server.Data.Entities;

public class TbCommGrp
{
    public string GrpCd { get; set; } = string.Empty;
    public string GrpNm { get; set; } = string.Empty;
    public string? GrpDesc { get; set; }
    public int DispOrd { get; set; } = 1;
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public virtual ICollection<TbCommCd> Codes { get; set; } = new List<TbCommCd>();
}
