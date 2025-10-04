using Microsoft.EntityFrameworkCore;

namespace Project.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project.Models.Post> Posts { get; set; } = null!;
        public DbSet<Project.Models.Comment> Comments { get; set; } = null!;
        public DbSet<Project.Models.Tag> Tags { get; set; } = null!;
        public DbSet<Project.Models.PostTags> PostTags { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project.Models.PostTags>()
                .HasKey(pt => new { pt.PostId, pt.TagId });

            modelBuilder.Entity<Project.Models.PostTags>()
                .HasOne(pt => pt.Post)
                .WithMany(p => p.PostTags)
                .HasForeignKey(pt => pt.PostId);

            modelBuilder.Entity<Project.Models.PostTags>()
                .HasOne(pt => pt.Tag)
                .WithMany(t => t.PostTags)
                .HasForeignKey(pt => pt.TagId);
        }
    }
}
