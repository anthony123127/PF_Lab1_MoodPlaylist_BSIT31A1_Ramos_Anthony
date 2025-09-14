using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Mood> Moods { get; set; }
        public DbSet<PlaylistMood> PlaylistMoods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PlaylistMood>()
                .HasKey(pm => new { pm.PlaylistId, pm.MoodId });
        }
    }
}
