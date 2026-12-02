namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 사내 지식 Q&A 답변 엔티티 (TB_KMS_QA_ANS)
/// </summary>
public class TbKmsQaAns
{
    /// <summary>
    /// 답변 고유 식별자 (PK, Identity)
    /// </summary>
    public long AnsId { get; set; }

    /// <summary>
    /// 질문 ID (FK)
    /// </summary>
    public long QaId { get; set; }

    /// <summary>
    /// 답변 본문
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 채택 여부 ('Y' / 'N')
    /// </summary>
    public string IsAccepted { get; set; } = "N";

    /// <summary>
    /// 추천수
    /// </summary>
    public int LikeCnt { get; set; } = 0;

    /// <summary>
    /// 답변 작성자 ID (FK)
    /// </summary>
    public string WriterId { get; set; } = null!;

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
    /// 소속 질문
    /// </summary>
    public virtual TbKmsQa Question { get; set; } = null!;

    /// <summary>
    /// 답변 작성자
    /// </summary>
    public virtual TbUser Writer { get; set; } = null!;
}
