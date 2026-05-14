using ImageOrganizer.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ImageOrganizer.Data;

/// <summary>
/// 数据库上下文
/// </summary>
public class ImageOrganizerDbContext : DbContext
{
    public DbSet<ImageItem> Images { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Album> Albums { get; set; }
    public DbSet<DuplicateGroup> DuplicateGroups { get; set; }

    public ImageOrganizerDbContext(DbContextOptions<ImageOrganizerDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 图片配置
        modelBuilder.Entity<ImageItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.FilePath).IsUnique();
            entity.HasIndex(e => e.FileName);
            entity.HasIndex(e => e.CreatedTime);
            entity.HasIndex(e => e.DateTaken);
            entity.HasIndex(e => e.Hash);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(2000);
        });

        // 分类配置
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(20);
            
            // 自引用关系
            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 标签配置
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Color).HasMaxLength(20);
        });

        // 相册配置
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // 重复组配置
        modelBuilder.Entity<DuplicateGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // 图片-分类多对多关系
        modelBuilder.Entity<ImageItem>()
            .HasMany(e => e.Categories)
            .WithMany(e => e.Images)
            .UsingEntity(j => j.ToTable("ImageCategories"));

        // 图片-标签多对多关系
        modelBuilder.Entity<ImageItem>()
            .HasMany(e => e.Tags)
            .WithMany(e => e.Images)
            .UsingEntity(j => j.ToTable("ImageTags"));

        // 相册-图片多对多关系
        modelBuilder.Entity<Album>()
            .HasMany(e => e.Images)
            .WithMany()
            .UsingEntity(j => j.ToTable("AlbumImages"));

        // 重复组-图片多对多关系
        modelBuilder.Entity<DuplicateGroup>()
            .HasMany(e => e.Images)
            .WithMany()
            .UsingEntity(j => j.ToTable("DuplicateGroupImages"));
    }
}
