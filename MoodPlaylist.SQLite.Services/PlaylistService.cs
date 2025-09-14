using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Services
{
    public class PlaylistService : IPlaylistService
    {
        private readonly ApplicationDbContext _context;

        public PlaylistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Playlist>> GetAllPlaylistsAsync()
        {
            return await _context.Playlists
                .Include(p => p.PlaylistMoods)
                    .ThenInclude(pm => pm.Mood)
                .Include(p => p.Tracks)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistByIdAsync(int id)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistMoods)
                    .ThenInclude(pm => pm.Mood)
                .Include(p => p.Tracks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Playlist> CreatePlaylistAsync(string name, List<int> moodIds)
        {
            var playlist = new Playlist
            {
                Name = name,
                Tracks = new List<Track>(),
                PlaylistMoods = new List<PlaylistMood>()
            };

            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();

            // Add mood associations
            if (moodIds?.Any() == true)
            {
                foreach (var moodId in moodIds)
                {
                    var playlistMood = new PlaylistMood
                    {
                        PlaylistId = playlist.Id,
                        MoodId = moodId
                    };
                    _context.PlaylistMoods.Add(playlistMood);
                }
                await _context.SaveChangesAsync();
            }

            return await GetPlaylistByIdAsync(playlist.Id) ?? playlist;
        }

        public async Task<bool> UpdatePlaylistAsync(int id, string name, List<int> moodIds)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistMoods)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (playlist == null) return false;

            playlist.Name = name;

            // Remove existing mood associations
            _context.PlaylistMoods.RemoveRange(playlist.PlaylistMoods);

            // Add new mood associations
            if (moodIds?.Any() == true)
            {
                foreach (var moodId in moodIds)
                {
                    playlist.PlaylistMoods.Add(new PlaylistMood
                    {
                        PlaylistId = id,
                        MoodId = moodId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePlaylistAsync(int id)
        {
            var playlist = await _context.Playlists.FindAsync(id);
            if (playlist == null) return false;

            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Track> AddTrackToPlaylistAsync(int playlistId, string title, string youtubeUrl)
        {
            var track = new Track
            {
                Title = title,
                YouTubeUrl = youtubeUrl,
                PlaylistId = playlistId
            };

            _context.Tracks.Add(track);
            await _context.SaveChangesAsync();
            return track;
        }

        public async Task<bool> RemoveTrackFromPlaylistAsync(int trackId)
        {
            var track = await _context.Tracks.FindAsync(trackId);
            if (track == null) return false;

            _context.Tracks.Remove(track);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Track>> GetPlaylistTracksAsync(int playlistId)
        {
            return await _context.Tracks
                .Where(t => t.PlaylistId == playlistId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Mood>> GetAllMoodsAsync()
        {
            return await _context.Moods.ToListAsync();
        }

        public async Task<Mood> CreateMoodAsync(string name)
        {
            var mood = new Mood { Name = name };
            _context.Moods.Add(mood);
            await _context.SaveChangesAsync();
            return mood;
        }

        public async Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistMoods)
                    .ThenInclude(pm => pm.Mood)
                .Include(p => p.Tracks)
                .Where(p => p.PlaylistMoods.Any(pm => pm.MoodId == moodId))
                .ToListAsync();
        }

        public async Task<IEnumerable<Playlist>> SearchPlaylistsAsync(string searchTerm)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistMoods)
                    .ThenInclude(pm => pm.Mood)
                .Include(p => p.Tracks)
                .Where(p => p.Name.Contains(searchTerm) ||
                           p.Tracks.Any(t => t.Title.Contains(searchTerm)) ||
                           p.PlaylistMoods.Any(pm => pm.Mood.Name.Contains(searchTerm)))
                .ToListAsync();
        }
    }
}
