using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Services
{
    public interface IPlaylistService
    {
        // Playlist operations
        Task<IEnumerable<Playlist>> GetAllPlaylistsAsync();
        Task<Playlist?> GetPlaylistByIdAsync(int id);
        Task<Playlist> CreatePlaylistAsync(string name, List<int> moodIds);
        Task<bool> UpdatePlaylistAsync(int id, string name, List<int> moodIds);
        Task<bool> DeletePlaylistAsync(int id);
        
        // Track operations
        Task<Track> AddTrackToPlaylistAsync(int playlistId, string title, string youtubeUrl);
        Task<bool> RemoveTrackFromPlaylistAsync(int trackId);
        Task<IEnumerable<Track>> GetPlaylistTracksAsync(int playlistId);
        
        // Mood operations
        Task<IEnumerable<Mood>> GetAllMoodsAsync();
        Task<Mood> CreateMoodAsync(string name);
        Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId);
        
        // Combined operations
        Task<IEnumerable<Playlist>> SearchPlaylistsAsync(string searchTerm);
    }
}
