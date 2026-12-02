namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 사내 지식 Q&A 질문 엔티티 (TB_KMS_QA)
/// </summary>
public class TbKmsQa
{
    /// <summary>
    /// 질문 식별자 (PK, Identity)
    /// </summary>
    public long QaId { get; set; }

    /// <summary>
    /// 분류 카테고리 ID (FK)
    /// </summary>
    public int CatId { get; set; }

    /// <summary>
    /// 질문 제목
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// 질문 상세 본문
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 해결 상태 (QA_OPEN, QA_SOLVED)
    /// </summary>
    public string StatusCd { get; set; } = "QA_OPEN";

    /// <summary>
    /// 채택된 답변 ID
    /// </summary>
    public long? AcceptedAnsId { get; set; }

    /// <summary>
    /// 조회수
    /// </summary>
    public int ViewCnt { get; set; } = 0;

    /// <summary>
    /// 답변 수
    /// </summary>
    public int AnswerCnt { get; set; } = 0;

    /// <summary>
    /// 작성자 ID (FK)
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
    /// 소속 카테고리
    /// </summary>
    public virtual TbKmsCategory Category { get; set; } = null!;

    /// <summary>
    /// 질문 작성자
    /// </summary>
    public virtual TbUser Writer { get; set; } = null!;

    /// <summary>
    /// 채택된 답변
    /// </summary>
    public virtual TbKmsQaAns? AcceptedAnswer { get; set; }

    /// <summary>
    /// 등록된 답변 컬렉션
    /// </summary>
    public virtual ICollection<TbKmsQaAns> Answers { get; set; } = new List<TbKmsQaAns>();
}
