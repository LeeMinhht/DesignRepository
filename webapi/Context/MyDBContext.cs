using Microsoft.EntityFrameworkCore;
using webapi.Models;

namespace webapi.Context
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions options) : base(options) { }

        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<New> News { get; set; }
        public DbSet<ImageGallery> ImageGalleries { get; set; }
        public DbSet<VideoGallery> VideoGalleries { get; set; }
        public DbSet<DocumentGallery> DocumentGalleries { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }
        public DbSet<HowDoI> HowDoIs { get; set; }
        public DbSet<QuickLinks> QuickLinks { get; set; }

        //Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Announcement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Image).IsRequired();
                entity.Property(e => e.CreateDate).IsRequired();
                entity.Property(e => e.Resource).IsRequired();
            });
            modelBuilder.Entity<New>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Image).IsRequired();
                entity.Property(e => e.CreateDate).IsRequired();
            });
            modelBuilder.Entity<ImageGallery>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Image).IsRequired();
            });
            modelBuilder.Entity<VideoGallery>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Video).IsRequired();
            });
            modelBuilder.Entity<DocumentGallery>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

            });
            modelBuilder.Entity<GalleryItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Image).IsRequired();
                //Relative(Mối quan hệ giữa các model(một nhiều - nhiều một...))
                entity.HasOne(e => e.DocumentGallery)
                .WithMany(e => e.GalleryItems)
                .HasForeignKey(e => e.DocumentGalleryId);   //đặt tên FK
            });
            modelBuilder.Entity<QuickLinks>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Image).IsRequired();
            });
            modelBuilder.Entity<HowDoI>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Icon).IsRequired();
            });
        }

    }
}
