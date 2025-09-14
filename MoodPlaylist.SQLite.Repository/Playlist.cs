using MoodPlaylist.SQLite.Repository;
using MoodPlaylist.SQLite.Repository.Models;
namespace MoodPlaylist.SQLite.Repository.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Name { get; set; }   // Playlist name
        public ICollection<Track> Tracks { get; set; }
        public ICollection<PlaylistMood> PlaylistMoods { get; set; }
    }
}
