using MoodPlaylist.SQLite.Repository;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Models
{
    public class Mood
    {
        public int Id { get; set; }
        public string Name { get; set; }   // e.g., Happy, Sad, Energetic
        public ICollection<PlaylistMood> PlaylistMoods { get; set; }
    }
}
