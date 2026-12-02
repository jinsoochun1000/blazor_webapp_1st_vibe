namespace Kms.Shared.DTOs.Kms;

public class KmsArticleDto
{
    public long ArticleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string DocType { get; set; } = string.Empty;
    public string DocTypeName { get; set; } = string.Empty;
    public string SecurityLevel { get; set; } = string.Empty;
    public string SecurityLevelName { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public int ViewCount { get; set; }
    public string UseYn { get; set; } = "Y";
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
