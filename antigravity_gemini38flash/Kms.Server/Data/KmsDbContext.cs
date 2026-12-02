using Microsoft.EntityFrameworkCore;
using Kms.Server.Data.Entities;

namespace Kms.Server.Data;

public class KmsDbContext : DbContext
{
    public KmsDbContext(DbContextOptions<KmsDbContext> options) : base(options)
    {
    }

    public DbSet<TbCommGrp> CommGrps => Set<TbCommGrp>();
    public DbSet<TbCommCd> CommCds => Set<TbCommCd>();
    public DbSet<TbUser> Users => Set<TbUser>();
    public DbSet<TbDept> Depts => Set<TbDept>();
    public DbSet<TbKmsDoc> KmsDocs => Set<TbKmsDoc>();
    public DbSet<TbKmsCategory> KmsCategories => Set<TbKmsCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TB_COMM_GRP
        modelBuilder.Entity<TbCommGrp>(entity =>
        {
            entity.ToTable("TB_COMM_GRP");
            entity.HasKey(e => e.GrpCd).HasName("PK_TB_COMM_GRP");
            entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(200);
            entity.Property(e => e.GrpNm).HasColumnName("GRP_NM").HasMaxLength(400);
            entity.Property(e => e.GrpDesc).HasColumnName("GRP_DESC").HasMaxLength(2000);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(1);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(4).HasDefaultValue("Y");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(200);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasMany(e => e.Codes)
                  .WithOne(c => c.Group)
                  .HasForeignKey(c => c.GrpCd)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // TB_COMM_CD
        modelBuilder.Entity<TbCommCd>(entity =>
        {
            entity.ToTable("TB_COMM_CD");
            entity.HasKey(e => new { e.GrpCd, e.CdId }).HasName("PK_TB_COMM_CD");
            entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(200);
            entity.Property(e => e.CdId).HasColumnName("CD_ID").HasMaxLength(200);
            entity.Property(e => e.CdNm).HasColumnName("CD_NM").HasMaxLength(400);
            entity.Property(e => e.CdEngNm).HasColumnName("CD_ENG_NM").HasMaxLength(400);
            entity.Property(e => e.CdDesc).HasColumnName("CD_DESC").HasMaxLength(2000);
            entity.Property(e => e.Attr1).HasColumnName("ATTR1").HasMaxLength(400);
            entity.Property(e => e.Attr2).HasColumnName("ATTR2").HasMaxLength(400);
            entity.Property(e => e.Attr3).HasColumnName("ATTR3").HasMaxLength(400);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(1);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(4).HasDefaultValue("Y");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(200);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");
        });

        // TB_DEPT
        modelBuilder.Entity<TbDept>(entity =>
        {
            entity.ToTable("TB_DEPT");
            entity.HasKey(e => e.DeptId).HasName("PK_TB_DEPT");
            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID").HasMaxLength(200);
            entity.Property(e => e.DeptNm).HasColumnName("DEPT_NM").HasMaxLength(400);
            entity.Property(e => e.UpperDeptId).HasColumnName("UPPER_DEPT_ID").HasMaxLength(200);
            entity.Property(e => e.DeptLvl).HasColumnName("DEPT_LVL").HasDefaultValue(1);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(1);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(4).HasDefaultValue("Y");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
        });

        // TB_USER
        modelBuilder.Entity<TbUser>(entity =>
        {
            entity.ToTable("TB_USER");
            entity.HasKey(e => e.UserId).HasName("PK_TB_USER");
            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(200);
            entity.Property(e => e.UserNm).HasColumnName("USER_NM").HasMaxLength(400);
            entity.Property(e => e.UserPwd).HasColumnName("USER_PWD").HasMaxLength(1024);
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(600);
            entity.Property(e => e.Phone).HasColumnName("PHONE").HasMaxLength(200);
            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID").HasMaxLength(200);
            entity.Property(e => e.Position).HasColumnName("POSITION").HasMaxLength(200);
            entity.Property(e => e.RoleCd).HasColumnName("ROLE_CD").HasMaxLength(200);
            entity.Property(e => e.StatusCd).HasColumnName("STATUS_CD").HasMaxLength(80);
            entity.Property(e => e.ProfileImgUrl).HasColumnName("PROFILE_IMG_URL").HasMaxLength(2000);
            entity.Property(e => e.LastLoginDt).HasColumnName("LAST_LOGIN_DT");
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(4).HasDefaultValue("Y");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(200);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Users)
                  .HasForeignKey(e => e.DeptId)
                  .IsRequired(false);
        });

        // TB_KMS_CATEGORY
        modelBuilder.Entity<TbKmsCategory>(entity =>
        {
            entity.ToTable("TB_KMS_CATEGORY");
            entity.HasKey(e => e.CatId).HasName("PK_TB_KMS_CATEGORY");
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.UpperCatId).HasColumnName("UPPER_CAT_ID");
            entity.Property(e => e.CatNm).HasColumnName("CAT_NM").HasMaxLength(400);
            entity.Property(e => e.CatDesc).HasColumnName("CAT_DESC").HasMaxLength(2000);
            entity.Property(e => e.CatLvl).HasColumnName("CAT_LVL").HasDefaultValue(1);
            entity.Property(e => e.IconNm).HasColumnName("ICON_NM").HasMaxLength(200);
            entity.Property(e => e.ColorHex).HasColumnName("COLOR_HEX").HasMaxLength(80);
            entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(1);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(4).HasDefaultValue("Y");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(200);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");
        });

        // TB_KMS_DOC
        modelBuilder.Entity<TbKmsDoc>(entity =>
        {
            entity.ToTable("TB_KMS_DOC");
            entity.HasKey(e => e.DocId).HasName("PK_TB_KMS_DOC");
            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.DocNo).HasColumnName("DOC_NO").HasMaxLength(100);
            entity.Property(e => e.CatId).HasColumnName("CAT_ID");
            entity.Property(e => e.DocTypeCd).HasColumnName("DOC_TYPE_CD").HasMaxLength(80);
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(1200);
            entity.Property(e => e.Summary).HasColumnName("SUMMARY").HasMaxLength(4000);
            entity.Property(e => e.Content).HasColumnName("CONTENT");
            entity.Property(e => e.SecGradeCd).HasColumnName("SEC_GRADE_CD").HasMaxLength(80);
            entity.Property(e => e.StatusCd).HasColumnName("STATUS_CD").HasMaxLength(80);
            entity.Property(e => e.VersionNo).HasColumnName("VERSION_NO").HasMaxLength(80);
            entity.Property(e => e.ViewCnt).HasColumnName("VIEW_CNT").HasDefaultValue(0);
            entity.Property(e => e.LikeCnt).HasColumnName("LIKE_CNT").HasDefaultValue(0);
            entity.Property(e => e.BookmarkCnt).HasColumnName("BOOKMARK_CNT").HasDefaultValue(0);
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(200);
            entity.Property(e => e.WriterDeptId).HasColumnName("WRITER_DEPT_ID").HasMaxLength(200);
            entity.Property(e => e.ApproverId).HasColumnName("APPROVER_ID").HasMaxLength(200);
            entity.Property(e => e.ApproveDt).HasColumnName("APPROVE_DT");
            entity.Property(e => e.ApproveComment).HasColumnName("APPROVE_COMMENT").HasMaxLength(2000);
            entity.Property(e => e.DelYn).HasColumnName("DEL_YN").HasMaxLength(4).HasDefaultValue("N");
            entity.Property(e => e.RegId).HasColumnName("REG_ID").HasMaxLength(200);
            entity.Property(e => e.RegDt).HasColumnName("REG_DT");
            entity.Property(e => e.ModId).HasColumnName("MOD_ID").HasMaxLength(200);
            entity.Property(e => e.ModDt).HasColumnName("MOD_DT");

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Documents)
                  .HasForeignKey(e => e.CatId)
                  .IsRequired(false);
        });
    }
}
