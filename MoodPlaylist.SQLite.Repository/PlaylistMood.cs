namespace MoodPlaylist.SQLite.Repository.Models
{
    // Join table for many-to-many relationship
    public class PlaylistMood
    {
        public int PlaylistId { get; set; }
        public Playlist Playlist { get; set; }

        public int MoodId { get; set; }
        public Mood Mood { get; set; }
    }
}
