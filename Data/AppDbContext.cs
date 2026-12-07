using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Models;

namespace Cinekoma.Data
{
    // Inherits from IdentityDbContext<AppUser> to include ASP.NET Core Identity tables (Users, Roles, etc.)
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Database tables (DbSets) for our application entities
        public DbSet<MediaItem> MediaItems { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Creator> Creators { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<WatchlistItem> WatchlistItems { get; set; }
        public DbSet<CustomList> CustomLists { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Required for Identity tables to be configured properly
            base.OnModelCreating(builder);

            // Prevent accidental deletion of a Genre or Creator if it is still linked to MediaItems
            builder.Entity<MediaItem>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.MediaItems)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MediaItem>()
                .HasOne(m => m.Creator)
                .WithMany(c => c.MediaItems)
                .HasForeignKey(m => m.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}