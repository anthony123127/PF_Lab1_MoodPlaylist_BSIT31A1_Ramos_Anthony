namespace MoodPlaylist.SQLite.Repository.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Title { get; set; }   // Track title
        public string YouTubeUrl { get; set; }
        public int PlaylistId { get; set; }
        public Playlist Playlist { get; set; }
    }
}
