using Microsoft.EntityFrameworkCore;
using KmsSystem.Server.Data.Entities;

namespace KmsSystem.Server.Data.Context;

/// <summary>
/// KMS 지식관리 시스템 EF Core 10 DbContext
/// rules.md 준수: Oracle 21c 대소문자 매핑 (ToTable, HasColumnName 명시적 대문자 설정)
/// </summary>
public class KmsDbContext : DbContext
{
    public KmsDbContext(DbContextOptions<KmsDbContext> options) : base(options)
    {
    }

    public virtual DbSet<TbCommGrp> CommGrps { get; set; } = null!;
    public virtual DbSet<TbCommCd> CommCds { get; set; } = null!;
    public virtual DbSet<TbDept> Depts { get; set; } = null!;
    public virtual DbSet<TbUser> Users { get; set; } = null!;
    public virtual DbSet<TbKmsCategory> Categories { get; set; } = null!;
    public virtual DbSet<TbKmsDoc> Documents { get; set; } = null!;
    public virtual DbSet<TbKmsDocHist> DocumentHistories { get; set; } = null!;
    public virtual DbSet<TbKmsTag> Tags { get; set; } = null!;
    public virtual DbSet<TbKmsDocTag> DocumentTags { get; set; } = null!;
    public virtual DbSet<TbKmsAttachFile> AttachFiles { get; set; } = null!;
    public virtual DbSet<TbKmsComment> Comments { get; set; } = null!;
    public virtual DbSet<TbKmsLike> Likes { get; set; } = null!;
    public virtual DbSet<TbKmsBookmark> Bookmarks { get; set; } = null!;
    public virtual DbSet<TbKmsQa> Qas { get; set; } = null!;
    public virtual DbSet<TbKmsQaAns> QaAnswers { get; set; } = null!;
    public virtual DbSet<TbKmsViewLog> ViewLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. TB_COMM_GRP (공통 코드 그룹)
        modelBuilder.Entity<TbCommGrp>(entity =>
        {
            entity.ToTable("TB_COMM_GRP");
            entity.HasKey(e => e.GrpCd).HasName("PK_TB_COMM_GRP");

            entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.GrpNm).HasColumnName("GRP_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.GrpDesc).HasColumnName("GRP_DESC").HasMaxLength(500).IsUnicode(true);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasMany(d => d.DetailCodes)
                  .WithOne(p => p.Group)
                  .HasForeignKey(d => d.GrpCd)
                  .HasConstraintName("FK_TB_COMM_CD_GRP")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 2. TB_COMM_CD (공통 상세 코드)
        modelBuilder.Entity<TbCommCd>(entity =>
        {
            entity.ToTable("TB_COMM_CD");
            entity.HasKey(e => new { e.GrpCd, e.CdId }).HasName("PK_TB_COMM_CD");

            entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.CdId).HasColumnName("CD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.CdNm).HasColumnName("CD_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.CdEngNm).HasColumnName("CD_ENG_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.CdDesc).HasColumnName("CD_DESC").HasMaxLength(500).IsUnicode(true);
            entity.Property(e => e.Attr1).HasColumnName("ATTR1").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.Attr2).HasColumnName("ATTR2").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.Attr3).HasColumnName("ATTR3").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");
        });

        // 3. TB_DEPT (부서)
        modelBuilder.Entity<TbDept>(entity =>
        {
            entity.ToTable("TB_DEPT");
            entity.HasKey(e => e.DeptId).HasName("PK_TB_DEPT");

            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DeptNm).HasColumnName("DEPT_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.UpperDeptId).HasColumnName("UPPER_DEPT_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DeptLvl).HasColumnName("DEPT_LVL").HasDefaultValue(1);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.UpperDept)
                  .WithMany(p => p.SubDepts)
                  .HasForeignKey(d => d.UpperDeptId)
                  .HasConstraintName("FK_TB_DEPT_UPPER");
        });

        // 4. TB_USER (사용자)
        modelBuilder.Entity<TbUser>(entity =>
        {
            entity.ToTable("TB_USER");
            entity.HasKey(e => e.UserId).HasName("PK_TB_USER");

            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.UserNm).HasColumnName("USER_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.UserPwd).HasColumnName("USER_PWD").HasMaxLength(256).IsUnicode(true);
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(150).IsUnicode(true);
            entity.Property(e => e.Phone).HasColumnName("PHONE").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.Position).HasColumnName("POSITION").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.RoleCd).HasColumnName("ROLE_CD").HasMaxLength(50).HasDefaultValue("ROLE_USER").IsUnicode(true);
            entity.Property(e => e.StatusCd).HasColumnName("STATUS_CD").HasMaxLength(20).HasDefaultValue("ACTIVE").IsUnicode(true);
            entity.Property(e => e.ProfileImgUrl).HasColumnName("PROFILE_IMG_URL").HasMaxLength(500).IsUnicode(true);
            entity.Property(e => e.LastLoginDt).HasColumnName("LAST_LOGIN_DT");
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.Dept)
                  .WithMany(p => p.Users)
                  .HasForeignKey(d => d.DeptId)
                  .HasConstraintName("FK_TB_USER_DEPT");
        });

        // 5. TB_KMS_CATEGORY (카테고리)
        modelBuilder.Entity<TbKmsCategory>(entity =>
        {
            entity.ToTable("TB_KMS_CATEGORY");
            entity.HasKey(e => e.CatId).HasName("PK_TB_KMS_CATEGORY");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.UpperCatId).HasColumnName("UPPER_CAT_ID");
            entity.Property(e => e.CatNm).HasColumnName("CAT_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.CatDesc).HasColumnName("CAT_DESC").HasMaxLength(500).IsUnicode(true);
            entity.Property(e => e.CatLvl).HasColumnName("CAT_LVL").HasDefaultValue(1);
            entity.Property(e => e.IconNm).HasColumnName("ICON_NM").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ColorHex).HasColumnName("COLOR_HEX").HasMaxLength(20).IsUnicode(true);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.UpperCategory)
                  .WithMany(p => p.SubCategories)
                  .HasForeignKey(d => d.UpperCatId)
                  .HasConstraintName("FK_TB_KMS_CAT_UPPER")
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // 6. TB_KMS_DOC (지식 문서)
        modelBuilder.Entity<TbKmsDoc>(entity =>
        {
            entity.ToTable("TB_KMS_DOC");
            entity.HasKey(e => e.DocId).HasName("PK_TB_KMS_DOC");
            entity.Property(e => e.DocId).HasColumnName("DOC_ID").ValueGeneratedOnAdd();

            entity.HasIndex(e => e.DocNo).IsUnique().HasDatabaseName("UQ_TB_KMS_DOC_NO");

            entity.Property(e => e.DocNo).HasColumnName("DOC_NO").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.DocTypeCd).HasColumnName("DOC_TYPE_CD").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(300).IsUnicode(true);
            entity.Property(e => e.Summary).HasColumnName("SUMMARY").HasMaxLength(1000).IsUnicode(true);
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsUnicode(true);
            entity.Property(e => e.ContentText).HasColumnName("CONTENT_TEXT").IsUnicode(true);
            entity.Property(e => e.SecGradeCd).HasColumnName("SEC_GRADE_CD").HasMaxLength(20).HasDefaultValue("SEC_NORMAL").IsUnicode(true);
            entity.Property(e => e.StatusCd).HasColumnName("STATUS_CD").HasMaxLength(20).HasDefaultValue("ST_PUBLISHED").IsUnicode(true);
            entity.Property(e => e.VersionNo).HasColumnName("VERSION_NO").HasMaxLength(20).HasDefaultValue("1.0").IsUnicode(true);
            entity.Property(e => e.ViewCnt).HasColumnName("VIEW_CNT").HasDefaultValue(0);
            entity.Property(e => e.LikeCnt).HasColumnName("LIKE_CNT").HasDefaultValue(0);
            entity.Property(e => e.BookmarkCnt).HasColumnName("BOOKMARK_CNT").HasDefaultValue(0);
            entity.Property(e => e.CommentCnt).HasColumnName("COMMENT_CNT").HasDefaultValue(0);
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.WriterDeptId).HasColumnName("WRITER_DEPT_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ApproverId).HasColumnName("APPROVER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ApproveDt).HasColumnName("APPROVE_DT");
            entity.Property(e => e.ApproveComment).HasColumnName("APPROVE_COMMENT").HasMaxLength(1000).IsUnicode(true);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).HasDefaultValue("SYSTEM").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.Category)
                  .WithMany(p => p.Documents)
                  .HasForeignKey(d => d.CatId)
                  .HasConstraintName("FK_TB_KMS_DOC_CAT");

            entity.HasOne(d => d.Writer)
                  .WithMany(p => p.WrittenDocuments)
                  .HasForeignKey(d => d.WriterId)
                  .HasConstraintName("FK_TB_KMS_DOC_USER");

            entity.HasOne(d => d.WriterDept)
                  .WithMany()
                  .HasForeignKey(d => d.WriterDeptId)
                  .HasConstraintName("FK_TB_KMS_DOC_DEPT");

            entity.HasOne(d => d.Approver)
                  .WithMany()
                  .HasForeignKey(d => d.ApproverId)
                  .HasConstraintName("FK_TB_KMS_DOC_APP");
        });

        // 7. TB_KMS_DOC_HIST (문서 버전 이력)
        modelBuilder.Entity<TbKmsDocHist>(entity =>
        {
            entity.ToTable("TB_KMS_DOC_HIST");
            entity.HasKey(e => e.HistId).HasName("PK_TB_KMS_DOC_HIST");
            entity.Property(e => e.HistId).HasColumnName("HIST_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.VersionNo).HasColumnName("VERSION_NO").HasMaxLength(20).IsUnicode(true);
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(300).IsUnicode(true);
            entity.Property(e => e.Summary).HasColumnName("SUMMARY").HasMaxLength(1000).IsUnicode(true);
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsUnicode(true);
            entity.Property(e => e.ChangeReason).HasColumnName("CHANGE_REASON").HasMaxLength(1000).IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.Histories)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_HIST_DOC")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Modifier)
                  .WithMany()
                  .HasForeignKey(d => d.RegId)
                  .HasConstraintName("FK_TB_KMS_HIST_USER");
        });

        // 8. TB_KMS_TAG (태그)
        modelBuilder.Entity<TbKmsTag>(entity =>
        {
            entity.ToTable("TB_KMS_TAG");
            entity.HasKey(e => e.TagId).HasName("PK_TB_KMS_TAG");
            entity.Property(e => e.TagId).HasColumnName("TAG_ID").ValueGeneratedOnAdd();

            entity.HasIndex(e => e.TagNm).IsUnique().HasDatabaseName("UQ_TB_KMS_TAG_NM");

            entity.Property(e => e.TagNm).HasColumnName("TAG_NM").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.TagColor).HasColumnName("TAG_COLOR").HasMaxLength(20).HasDefaultValue("#594AE2").IsUnicode(true);
            entity.Property(e => e.UsageCnt).HasColumnName("USAGE_CNT").HasDefaultValue(0);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
        });

        // 9. TB_KMS_DOC_TAG (문서-태그 매핑)
        modelBuilder.Entity<TbKmsDocTag>(entity =>
        {
            entity.ToTable("TB_KMS_DOC_TAG");
            entity.HasKey(e => new { e.DocId, e.TagId }).HasName("PK_TB_KMS_DOC_TAG");

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.TagId).HasColumnName("TAG_ID");
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.DocTags)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_DT_DOC")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Tag)
                  .WithMany(p => p.DocTags)
                  .HasForeignKey(d => d.TagId)
                  .HasConstraintName("FK_TB_KMS_DT_TAG")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 10. TB_KMS_ATTACH_FILE (첨부파일)
        modelBuilder.Entity<TbKmsAttachFile>(entity =>
        {
            entity.ToTable("TB_KMS_ATTACH_FILE");
            entity.HasKey(e => e.FileId).HasName("PK_TB_KMS_ATTACH_FILE");
            entity.Property(e => e.FileId).HasColumnName("FILE_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.FileName).HasColumnName("FILE_NAME").HasMaxLength(260).IsUnicode(true);
            entity.Property(e => e.StoredName).HasColumnName("STORED_NAME").HasMaxLength(260).IsUnicode(true);
            entity.Property(e => e.FilePath).HasColumnName("FILE_PATH").HasMaxLength(500).IsUnicode(true);
            entity.Property(e => e.FileExt).HasColumnName("FILE_EXT").HasMaxLength(20).IsUnicode(true);
            entity.Property(e => e.FileSize).HasColumnName("FILE_SIZE");
            entity.Property(e => e.MimeType).HasColumnName("MIME_TYPE").HasMaxLength(100).IsUnicode(true);
            entity.Property(e => e.DownCnt).HasColumnName("DOWN_CNT").HasDefaultValue(0);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.AttachFiles)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_FILE_DOC")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 11. TB_KMS_COMMENT (댓글)
        modelBuilder.Entity<TbKmsComment>(entity =>
        {
            entity.ToTable("TB_KMS_COMMENT");
            entity.HasKey(e => e.CommentId).HasName("PK_TB_KMS_COMMENT");
            entity.Property(e => e.CommentId).HasColumnName("COMMENT_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.UpperCommentId).HasColumnName("UPPER_COMMENT_ID");
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.Content).HasColumnName("CONTENT").HasMaxLength(2000).IsUnicode(true);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.Comments)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_CMT_DOC")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.UpperComment)
                  .WithMany(p => p.SubComments)
                  .HasForeignKey(d => d.UpperCommentId)
                  .HasConstraintName("FK_TB_KMS_CMT_UPPER")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Writer)
                  .WithMany()
                  .HasForeignKey(d => d.WriterId)
                  .HasConstraintName("FK_TB_KMS_CMT_USER");
        });

        // 12. TB_KMS_LIKE (추천)
        modelBuilder.Entity<TbKmsLike>(entity =>
        {
            entity.ToTable("TB_KMS_LIKE");
            entity.HasKey(e => new { e.DocId, e.UserId }).HasName("PK_TB_KMS_LIKE");

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.Likes)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_LIKE_DOC")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.User)
                  .WithMany()
                  .HasForeignKey(d => d.UserId)
                  .HasConstraintName("FK_TB_KMS_LIKE_USER")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 13. TB_KMS_BOOKMARK (북마크)
        modelBuilder.Entity<TbKmsBookmark>(entity =>
        {
            entity.ToTable("TB_KMS_BOOKMARK");
            entity.HasKey(e => new { e.UserId, e.DocId }).HasName("PK_TB_KMS_BOOKMARK");

            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.Memo).HasColumnName("MEMO").HasMaxLength(300).IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.User)
                  .WithMany()
                  .HasForeignKey(d => d.UserId)
                  .HasConstraintName("FK_TB_KMS_BMK_USER")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Document)
                  .WithMany(p => p.Bookmarks)
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_BMK_DOC")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 14. TB_KMS_QA (Q&A 질문)
        modelBuilder.Entity<TbKmsQa>(entity =>
        {
            entity.ToTable("TB_KMS_QA");
            entity.HasKey(e => e.QaId).HasName("PK_TB_KMS_QA");
            entity.Property(e => e.QaId).HasColumnName("QA_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(300).IsUnicode(true);
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsUnicode(true);
            entity.Property(e => e.StatusCd).HasColumnName("STATUS_CD").HasMaxLength(20).HasDefaultValue("QA_OPEN").IsUnicode(true);
            entity.Property(e => e.AcceptedAnsId).HasColumnName("ACCEPTED_ANS_ID");
            entity.Property(e => e.ViewCnt).HasColumnName("VIEW_CNT").HasDefaultValue(0);
            entity.Property(e => e.AnswerCnt).HasColumnName("ANSWER_CNT").HasDefaultValue(0);
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.Category)
                  .WithMany()
                  .HasForeignKey(d => d.CatId)
                  .HasConstraintName("FK_TB_KMS_QA_CAT");

            entity.HasOne(d => d.Writer)
                  .WithMany()
                  .HasForeignKey(d => d.WriterId)
                  .HasConstraintName("FK_TB_KMS_QA_USER");

            entity.HasOne(d => d.AcceptedAnswer)
                  .WithMany()
                  .HasForeignKey(d => d.AcceptedAnsId)
                  .IsRequired(false);
        });

        // 15. TB_KMS_QA_ANS (Q&A 답변)
        modelBuilder.Entity<TbKmsQaAns>(entity =>
        {
            entity.ToTable("TB_KMS_QA_ANS");
            entity.HasKey(e => e.AnsId).HasName("PK_TB_KMS_QA_ANS");
            entity.Property(e => e.AnsId).HasColumnName("ANS_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.QaId).HasColumnName("QA_ID");
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsUnicode(true);
            entity.Property(e => e.IsAccepted).HasColumnName("IS_ACCEPTED").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.LikeCnt).HasColumnName("LIKE_CNT").HasDefaultValue(0);
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(1).HasDefaultValue("N").IsUnicode(true);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT").HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(d => d.Question)
                  .WithMany(p => p.Answers)
                  .HasForeignKey(d => d.QaId)
                  .HasConstraintName("FK_TB_KMS_ANS_QA")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Writer)
                  .WithMany()
                  .HasForeignKey(d => d.WriterId)
                  .HasConstraintName("FK_TB_KMS_ANS_USER");
        });

        // 16. TB_KMS_VIEW_LOG (열람 로그)
        modelBuilder.Entity<TbKmsViewLog>(entity =>
        {
            entity.ToTable("TB_KMS_VIEW_LOG");
            entity.HasKey(e => e.LogId).HasName("PK_TB_KMS_VIEW_LOG");
            entity.Property(e => e.LogId).HasColumnName("LOG_ID").ValueGeneratedOnAdd();

            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.ClientIp).HasColumnName("CLIENT_IP").HasMaxLength(50).IsUnicode(true);
            entity.Property(e => e.UserAgent).HasColumnName("USER_AGENT").HasMaxLength(300).IsUnicode(true);
            entity.Property(e => e.ViewDt).HasColumnName("VIEW_DT").HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Document)
                  .WithMany()
                  .HasForeignKey(d => d.DocId)
                  .HasConstraintName("FK_TB_KMS_LOG_DOC")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.User)
                  .WithMany()
                  .HasForeignKey(d => d.UserId)
                  .HasConstraintName("FK_TB_KMS_LOG_USER");
        });
    }
}
