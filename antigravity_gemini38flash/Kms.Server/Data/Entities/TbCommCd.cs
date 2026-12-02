namespace Kms.Server.Data.Entities;

public class TbCommCd
{
    public string GrpCd { get; set; } = string.Empty;
    public string CdId { get; set; } = string.Empty;
    public string CdNm { get; set; } = string.Empty;
    public string? CdEngNm { get; set; }
    public string? CdDesc { get; set; }
    public string? Attr1 { get; set; }
    public string? Attr2 { get; set; }
    public string? Attr3 { get; set; }
    public int DispOrd { get; set; } = 1;
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public virtual TbCommGrp? Group { get; set; }
}
