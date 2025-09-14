using System.ComponentModel.DataAnnotations;
using MoodPlaylist.SQLite.Repository.Models;

namespace PF_Lab1_MoodPlaylist_BSIT31A1_Ramos_Anthony.Models
{
    public class CreatePlaylistViewModel
    {
        [Required(ErrorMessage = "Playlist name is required")]
        [StringLength(100, ErrorMessage = "Playlist name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Select Moods")]
        public List<int> SelectedMoodIds { get; set; } = new List<int>();

        public List<Mood> AvailableMoods { get; set; } = new List<Mood>();
    }

    public class EditPlaylistViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Playlist name is required")]
        [StringLength(100, ErrorMessage = "Playlist name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Select Moods")]
        public List<int> SelectedMoodIds { get; set; } = new List<int>();

        public List<Mood> AvailableMoods { get; set; } = new List<Mood>();
    }

    public class AddTrackViewModel
    {
        public int PlaylistId { get; set; }
        
        public string PlaylistName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Track title is required")]
        [StringLength(200, ErrorMessage = "Track title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "YouTube URL is required")]
        [Url(ErrorMessage = "Please enter a valid YouTube URL")]
        [Display(Name = "YouTube URL")]
        public string YouTubeUrl { get; set; } = string.Empty;
    }

    public class PlaylistDetailsViewModel
    {
        public Playlist Playlist { get; set; } = new Playlist();
        public List<Track> Tracks { get; set; } = new List<Track>();
        public List<Mood> Moods { get; set; } = new List<Mood>();
    }

    public class PlaylistIndexViewModel
    {
        public List<Playlist> Playlists { get; set; } = new List<Playlist>();
        public string SearchTerm { get; set; } = string.Empty;
        public List<Mood> AllMoods { get; set; } = new List<Mood>();
        public int? SelectedMoodId { get; set; }
    }

    public class CreateMoodViewModel
    {
        [Required(ErrorMessage = "Mood name is required")]
        [StringLength(50, ErrorMessage = "Mood name cannot exceed 50 characters")]
        public string Name { get; set; } = string.Empty;
    }
}
