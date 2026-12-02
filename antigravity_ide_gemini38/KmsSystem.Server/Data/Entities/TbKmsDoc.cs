using KmsSystem.Server.Data.Common;

namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 마스터 엔티티 (TB_KMS_DOC)
/// </summary>
public class TbKmsDoc : AuditEntity
{
    /// <summary>
    /// 문서 고유 식별자 (PK, Identity)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 문서 관리번호 (Unique, 예: KMS-2026-0001)
    /// </summary>
    public string DocNo { get; set; } = null!;

    /// <summary>
    /// 소속 카테고리 ID (FK)
    /// </summary>
    public int CatId { get; set; }

    /// <summary>
    /// 문서 유형 코드 (DOC_TECH, DOC_MANUAL, DOC_TROUBLE 등)
    /// </summary>
    public string DocTypeCd { get; set; } = null!;

    /// <summary>
    /// 문서 제목
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// 문서 요약
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// 본문 전체 내용 (Markdown / HTML)
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 검색용 순수 텍스트 본문
    /// </summary>
    public string? ContentText { get; set; }

    /// <summary>
    /// 보안 등급 코드 (SEC_NORMAL, SEC_INTERNAL, SEC_CONFIDENTIAL)
    /// </summary>
    public string SecGradeCd { get; set; } = "SEC_NORMAL";

    /// <summary>
    /// 문서 상태 코드 (ST_DRAFT, ST_REQUEST, ST_PUBLISHED, ST_REJECTED)
    /// </summary>
    public string StatusCd { get; set; } = "ST_PUBLISHED";

    /// <summary>
    /// 현재 버전 번호 (예: 1.0, 1.1)
    /// </summary>
    public string VersionNo { get; set; } = "1.0";

    /// <summary>
    /// 조회수
    /// </summary>
    public int ViewCnt { get; set; } = 0;

    /// <summary>
    /// 추천수
    /// </summary>
    public int LikeCnt { get; set; } = 0;

    /// <summary>
    /// 북마크수
    /// </summary>
    public int BookmarkCnt { get; set; } = 0;

    /// <summary>
    /// 댓글수
    /// </summary>
    public int CommentCnt { get; set; } = 0;

    /// <summary>
    /// 작성자 ID (FK)
    /// </summary>
    public string WriterId { get; set; } = null!;

    /// <summary>
    /// 작성자 소속 부서 ID (FK)
    /// </summary>
    public string WriterDeptId { get; set; } = null!;

    /// <summary>
    /// 승인/검토자 ID (FK)
    /// </summary>
    public string? ApproverId { get; set; }

    /// <summary>
    /// 승인 일시
    /// </summary>
    public DateTime? ApproveDt { get; set; }

    /// <summary>
    /// 승인/반려 의견
    /// </summary>
    public string? ApproveComment { get; set; }

    /// <summary>
    /// 삭제 여부 ('Y' / 'N')
    /// </summary>
    public string DelYn { get; set; } = "N";

    /// <summary>
    /// 소속 카테고리
    /// </summary>
    public virtual TbKmsCategory Category { get; set; } = null!;

    /// <summary>
    /// 작성자
    /// </summary>
    public virtual TbUser Writer { get; set; } = null!;

    /// <summary>
    /// 작성자 부서
    /// </summary>
    public virtual TbDept WriterDept { get; set; } = null!;

    /// <summary>
    /// 승인자
    /// </summary>
    public virtual TbUser? Approver { get; set; }

    /// <summary>
    /// 버전 변경 이력 컬렉션
    /// </summary>
    public virtual ICollection<TbKmsDocHist> Histories { get; set; } = new List<TbKmsDocHist>();

    /// <summary>
    /// 문서 태그 매핑 컬렉션
    /// </summary>
    public virtual ICollection<TbKmsDocTag> DocTags { get; set; } = new List<TbKmsDocTag>();

    /// <summary>
    /// 첨부파일 목록
    /// </summary>
    public virtual ICollection<TbKmsAttachFile> AttachFiles { get; set; } = new List<TbKmsAttachFile>();

    /// <summary>
    /// 피드백 댓글 목록
    /// </summary>
    public virtual ICollection<TbKmsComment> Comments { get; set; } = new List<TbKmsComment>();

    /// <summary>
    /// 추천 목록
    /// </summary>
    public virtual ICollection<TbKmsLike> Likes { get; set; } = new List<TbKmsLike>();

    /// <summary>
    /// 북마크 목록
    /// </summary>
    public virtual ICollection<TbKmsBookmark> Bookmarks { get; set; } = new List<TbKmsBookmark>();
}
