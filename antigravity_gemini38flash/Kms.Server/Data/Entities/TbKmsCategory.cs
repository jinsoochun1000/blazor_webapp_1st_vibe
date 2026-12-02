namespace Kms.Server.Data.Entities;

public class TbKmsCategory
{
    public long CatId { get; set; }
    public long? UpperCatId { get; set; }
    public string CatNm { get; set; } = string.Empty;
    public string? CatDesc { get; set; }
    public int CatLvl { get; set; } = 1;
    public string? IconNm { get; set; }
    public string? ColorHex { get; set; }
    public int DispOrd { get; set; } = 1;
    public string UseYn { get; set; } = "Y";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public virtual ICollection<TbKmsDoc> Documents { get; set; } = new List<TbKmsDoc>();
}
