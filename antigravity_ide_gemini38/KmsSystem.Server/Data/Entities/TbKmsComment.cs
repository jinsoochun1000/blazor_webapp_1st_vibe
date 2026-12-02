namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 댓글/피드백 엔티티 (TB_KMS_COMMENT)
/// </summary>
public class TbKmsComment
{
    /// <summary>
    /// 댓글 식별자 (PK, Identity)
    /// </summary>
    public long CommentId { get; set; }

    /// <summary>
    /// 대상 지식 문서 ID (FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 상위 댓글 ID (대댓글 지원)
    /// </summary>
    public long? UpperCommentId { get; set; }

    /// <summary>
    /// 작성자 ID (FK)
    /// </summary>
    public string WriterId { get; set; } = null!;

    /// <summary>
    /// 댓글 본문 내용
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 삭제 여부 ('Y' / 'N')
    /// </summary>
    public string DelYn { get; set; } = "N";

    /// <summary>
    /// 등록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 수정 일시
    /// </summary>
    public DateTime? ModDt { get; set; }

    /// <summary>
    /// 소속 지식 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;

    /// <summary>
    /// 상위 댓글
    /// </summary>
    public virtual TbKmsComment? UpperComment { get; set; }

    /// <summary>
    /// 하위 대댓글 목록
    /// </summary>
    public virtual ICollection<TbKmsComment> SubComments { get; set; } = new List<TbKmsComment>();

    /// <summary>
    /// 작성자
    /// </summary>
    public virtual TbUser Writer { get; set; } = null!;
}
