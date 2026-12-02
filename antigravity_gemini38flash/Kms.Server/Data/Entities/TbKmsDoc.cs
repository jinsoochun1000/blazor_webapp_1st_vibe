namespace Kms.Server.Data.Entities;

public class TbKmsDoc
{
    public long DocId { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public long CatId { get; set; }
    public string DocTypeCd { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string Content { get; set; } = string.Empty;
    public string SecGradeCd { get; set; } = "SEC_NORMAL";
    public string StatusCd { get; set; } = "ST_PUBLISHED";
    public string VersionNo { get; set; } = "1.0";
    public int ViewCnt { get; set; }
    public int LikeCnt { get; set; }
    public int BookmarkCnt { get; set; }
    public string WriterId { get; set; } = string.Empty;
    public string? WriterDeptId { get; set; }
    public string? ApproverId { get; set; }
    public DateTime? ApproveDt { get; set; }
    public string? ApproveComment { get; set; }
    public string DelYn { get; set; } = "N";
    public string RegId { get; set; } = "SYSTEM";
    public DateTime RegDt { get; set; } = DateTime.Now;
    public string? ModId { get; set; }
    public DateTime? ModDt { get; set; }

    public virtual TbKmsCategory? Category { get; set; }
}
