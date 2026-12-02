namespace Kms.Shared.Models;

public class KmsDocSummaryDto
{
    public long DocId { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public long CatId { get; set; }
    public string CatNm { get; set; } = string.Empty;
    public string DocTypeCd { get; set; } = string.Empty;
    public string DocTypeNm { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string SecGradeCd { get; set; } = string.Empty;
    public string StatusCd { get; set; } = string.Empty;
    public string VersionNo { get; set; } = "1.0";
    public int ViewCnt { get; set; }
    public int LikeCnt { get; set; }
    public int BookmarkCnt { get; set; }
    public string WriterId { get; set; } = string.Empty;
    public string WriterNm { get; set; } = string.Empty;
    public DateTime RegDt { get; set; }
}

public class KmsDocDetailDto : KmsDocSummaryDto
{
    public string Content { get; set; } = string.Empty;
    public string? WriterDeptId { get; set; }
    public string? WriterDeptNm { get; set; }
    public string? ApproverId { get; set; }
    public string? ApproverNm { get; set; }
    public DateTime? ApproveDt { get; set; }
    public string? ApproveComment { get; set; }
}

public class KmsCategoryDto
{
    public long CatId { get; set; }
    public string CatNm { get; set; } = string.Empty;
    public long? UpperCatId { get; set; }
    public int CatLvl { get; set; }
    public int DispOrd { get; set; }
    public string UseYn { get; set; } = "Y";
    public int DocCount { get; set; }
}
