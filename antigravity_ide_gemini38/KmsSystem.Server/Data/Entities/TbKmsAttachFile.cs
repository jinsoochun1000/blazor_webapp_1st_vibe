namespace KmsSystem.Server.Data.Entities;

/// <summary>
/// 지식 문서 첨부파일 메타데이터 엔티티 (TB_KMS_ATTACH_FILE)
/// </summary>
public class TbKmsAttachFile
{
    /// <summary>
    /// 파일 고유 식별자 (PK, Identity)
    /// </summary>
    public long FileId { get; set; }

    /// <summary>
    /// 소속 문서 ID (FK)
    /// </summary>
    public long DocId { get; set; }

    /// <summary>
    /// 원본 파일명
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 서버 저장 파일명 (UUID)
    /// </summary>
    public string StoredName { get; set; } = null!;

    /// <summary>
    /// 파일 저장 경로
    /// </summary>
    public string FilePath { get; set; } = null!;

    /// <summary>
    /// 확장자 (pdf, docx, png 등)
    /// </summary>
    public string FileExt { get; set; } = null!;

    /// <summary>
    /// 파일 크기 (Bytes)
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// MIME 형식
    /// </summary>
    public string? MimeType { get; set; }

    /// <summary>
    /// 다운로드 수
    /// </summary>
    public int DownCnt { get; set; } = 0;

    /// <summary>
    /// 삭제 여부 ('Y' / 'N')
    /// </summary>
    public string DelYn { get; set; } = "N";

    /// <summary>
    /// 등록자 ID
    /// </summary>
    public string RegId { get; set; } = null!;

    /// <summary>
    /// 등록 일시
    /// </summary>
    public DateTime RegDt { get; set; } = DateTime.Now;

    /// <summary>
    /// 소속 문서
    /// </summary>
    public virtual TbKmsDoc Document { get; set; } = null!;
}
