using Kms.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kms.Server.Data;

public class KmsDbContext : DbContext
{
    public KmsDbContext(DbContextOptions<KmsDbContext> options) : base(options)
    {
    }

    public DbSet<SysCodeGroup> SysCodeGroups => Set<SysCodeGroup>();
    public DbSet<SysCodeDetail> SysCodeDetails => Set<SysCodeDetail>();
    public DbSet<KmsArticle> KmsArticles => Set<KmsArticle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SYS_CODE_GROUP 설정
        modelBuilder.Entity<SysCodeGroup>(entity =>
        {
            entity.ToTable("SYS_CODE_GROUP");
            entity.HasKey(e => e.GroupId);
            entity.Property(e => e.GroupId).HasColumnName("GROUP_ID").HasMaxLength(50).IsRequired();
            entity.Property(e => e.GroupName).HasColumnName("GROUP_NAME").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasMaxLength(500);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsRequired();
            entity.Property(e => e.SortOrder).HasColumnName("SORT_ORDER").HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT");
            entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY").HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");
            entity.Property(e => e.UpdatedBy).HasColumnName("UPDATED_BY").HasMaxLength(50);

            entity.HasMany(e => e.CodeDetails)
                  .WithOne(d => d.CodeGroup)
                  .HasForeignKey(d => d.GroupId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // SYS_CODE_DETAIL 복합키 설정
        modelBuilder.Entity<SysCodeDetail>(entity =>
        {
            entity.ToTable("SYS_CODE_DETAIL");
            entity.HasKey(e => new { e.GroupId, e.Code });
            entity.Property(e => e.GroupId).HasColumnName("GROUP_ID").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Code).HasColumnName("CODE").HasMaxLength(50).IsRequired();
            entity.Property(e => e.CodeName).HasColumnName("CODE_NAME").HasMaxLength(100).IsRequired();
            entity.Property(e => e.CodeValue).HasColumnName("CODE_VALUE").HasMaxLength(200);
            entity.Property(e => e.Attr1).HasColumnName("ATTR1").HasMaxLength(100);
            entity.Property(e => e.Attr2).HasColumnName("ATTR2").HasMaxLength(100);
            entity.Property(e => e.Attr3).HasColumnName("ATTR3").HasMaxLength(100);
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasMaxLength(500);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsRequired();
            entity.Property(e => e.SortOrder).HasColumnName("SORT_ORDER").HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT");
            entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY").HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");
            entity.Property(e => e.UpdatedBy).HasColumnName("UPDATED_BY").HasMaxLength(50);
        });

        // KMS_ARTICLE 설정
        modelBuilder.Entity<KmsArticle>(entity =>
        {
            entity.ToTable("KMS_ARTICLE");
            entity.HasKey(e => e.ArticleId);
            entity.Property(e => e.ArticleId).HasColumnName("ARTICLE_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsRequired();
            entity.Property(e => e.CategoryCode).HasColumnName("CATEGORY_CODE").HasMaxLength(50);
            entity.Property(e => e.DocType).HasColumnName("DOC_TYPE").HasMaxLength(50);
            entity.Property(e => e.SecurityLevel).HasColumnName("SECURITY_LEVEL").HasMaxLength(50);
            entity.Property(e => e.Tags).HasColumnName("TAGS").HasMaxLength(300);
            entity.Property(e => e.ViewCount).HasColumnName("VIEW_COUNT").HasDefaultValue(0);
            entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y");
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT");
            entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY").HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");
            entity.Property(e => e.UpdatedBy).HasColumnName("UPDATED_BY").HasMaxLength(50);
        });
    }
}
