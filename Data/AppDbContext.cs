using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineStories.API.Entities;

namespace OnlineStories.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> User => Set<User>();
        public DbSet<Favorite> Favorite => Set<Favorite>();
        public DbSet<Story> Story => Set<Story>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(120);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(120);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired();
            });
            modelBuilder.Entity<Story>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Title).IsRequired().HasMaxLength(150);
                entity.Property(s => s.Summary).IsRequired().HasMaxLength(500);
                entity.Property(s => s.Content).IsRequired().HasColumnType("longtext");

                entity.HasOne(s => s.Author)
                      .WithMany(u => u.Storie)
                      .HasForeignKey(s => s.AuthorId)
                      .OnDelete(DeleteBehavior.Cascade);

            });
            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasKey(f => new { f.UserId, f.StoryId });

                entity.HasOne(f => f.User)
                      .WithMany(u => u.Favorities)
                      .HasForeignKey(f => f.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Story)
                      .WithMany(s => s.FavoritedBy)
                      .HasForeignKey(f => f.StoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
