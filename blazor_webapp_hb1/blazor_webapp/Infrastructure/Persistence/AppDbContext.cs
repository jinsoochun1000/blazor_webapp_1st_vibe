using blazor_webapp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace blazor_webapp.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TbUser> Users => Set<TbUser>();
    public DbSet<TbBoard> Boards => Set<TbBoard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TbUser>(entity =>
        {
            entity.ToTable("TB_USERS");
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId).HasColumnName("USER_ID").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Password).HasColumnName("PASSWORD").HasMaxLength(255).IsRequired();
            entity.Property(e => e.UserName).HasColumnName("USER_NAME").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(150);
            entity.Property(e => e.Role).HasColumnName("ROLE").HasMaxLength(20).IsRequired();
            entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");
        });

        modelBuilder.Entity<TbBoard>(entity =>
        {
            entity.ToTable("TB_BOARD");
            entity.HasKey(e => e.BoardId);

            entity.Property(e => e.BoardId).HasColumnName("BOARD_ID").IsRequired();
            entity.Property(e => e.Title).HasColumnName("TITLE").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Content).HasColumnName("CONTENT").IsRequired();
            entity.Property(e => e.WriterId).HasColumnName("WRITER_ID").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Category).HasColumnName("CATEGORY").HasMaxLength(50).IsRequired();
            entity.Property(e => e.ViewCount).HasColumnName("VIEW_COUNT").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");
        });
    }
}
