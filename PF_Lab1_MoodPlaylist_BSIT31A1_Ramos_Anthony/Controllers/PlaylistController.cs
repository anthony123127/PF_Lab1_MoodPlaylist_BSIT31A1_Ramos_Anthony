using Microsoft.AspNetCore.Mvc;
using MoodPlaylist.SQLite.Services;
using PF_Lab1_MoodPlaylist_BSIT31A1_Ramos_Anthony.Models;

namespace PF_Lab1_MoodPlaylist_BSIT31A1_Ramos_Anthony.Controllers
{
    public class PlaylistController : Controller
    {
        private readonly IPlaylistService _playlistService;

        public PlaylistController(IPlaylistService playlistService)
        {
            _playlistService = playlistService;
        }

        // GET: Playlist
        public async Task<IActionResult> Index(string searchTerm = "", int? moodId = null)
        {
            var viewModel = new PlaylistIndexViewModel
            {
                SearchTerm = searchTerm,
                SelectedMoodId = moodId,
                AllMoods = (await _playlistService.GetAllMoodsAsync()).ToList()
            };

            if (!string.IsNullOrEmpty(searchTerm))
            {
                viewModel.Playlists = (await _playlistService.SearchPlaylistsAsync(searchTerm)).ToList();
            }
            else if (moodId.HasValue)
            {
                viewModel.Playlists = (await _playlistService.GetPlaylistsByMoodAsync(moodId.Value)).ToList();
            }
            else
            {
                viewModel.Playlists = (await _playlistService.GetAllPlaylistsAsync()).ToList();
            }

            return View(viewModel);
        }

        // GET: Playlist/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var viewModel = new PlaylistDetailsViewModel
            {
                Playlist = playlist,
                Tracks = playlist.Tracks?.ToList() ?? new List<MoodPlaylist.SQLite.Repository.Models.Track>(),
                Moods = playlist.PlaylistMoods?.Select(pm => pm.Mood).ToList() ?? new List<MoodPlaylist.SQLite.Repository.Models.Mood>()
            };

            return View(viewModel);
        }

        // GET: Playlist/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreatePlaylistViewModel
            {
                AvailableMoods = (await _playlistService.GetAllMoodsAsync()).ToList()
            };
            return View(viewModel);
        }

        // POST: Playlist/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePlaylistViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _playlistService.CreatePlaylistAsync(model.Name, model.SelectedMoodIds);
                    TempData["Success"] = "Playlist created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating the playlist: " + ex.Message);
                }
            }

            model.AvailableMoods = (await _playlistService.GetAllMoodsAsync()).ToList();
            return View(model);
        }

        // GET: Playlist/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var viewModel = new EditPlaylistViewModel
            {
                Id = playlist.Id,
                Name = playlist.Name,
                SelectedMoodIds = playlist.PlaylistMoods?.Select(pm => pm.MoodId).ToList() ?? new List<int>(),
                AvailableMoods = (await _playlistService.GetAllMoodsAsync()).ToList()
            };

            return View(viewModel);
        }

        // POST: Playlist/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPlaylistViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var success = await _playlistService.UpdatePlaylistAsync(model.Id, model.Name, model.SelectedMoodIds);
                    if (success)
                    {
                        TempData["Success"] = "Playlist updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Playlist not found.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while updating the playlist: " + ex.Message);
                }
            }

            model.AvailableMoods = (await _playlistService.GetAllMoodsAsync()).ToList();
            return View(model);
        }

        // GET: Playlist/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            return View(playlist);
        }

        // POST: Playlist/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var success = await _playlistService.DeletePlaylistAsync(id);
                if (success)
                {
                    TempData["Success"] = "Playlist deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Playlist not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while deleting the playlist: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Playlist/AddTrack/5
        public async Task<IActionResult> AddTrack(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            var viewModel = new AddTrackViewModel
            {
                PlaylistId = id,
                PlaylistName = playlist.Name
            };

            return View(viewModel);
        }

        // POST: Playlist/AddTrack
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTrack(AddTrackViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _playlistService.AddTrackToPlaylistAsync(model.PlaylistId, model.Title, model.YouTubeUrl);
                    TempData["Success"] = "Track added successfully!";
                    return RedirectToAction(nameof(Details), new { id = model.PlaylistId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while adding the track: " + ex.Message);
                }
            }

            var playlist = await _playlistService.GetPlaylistByIdAsync(model.PlaylistId);
            model.PlaylistName = playlist?.Name ?? "";
            return View(model);
        }

        // POST: Playlist/RemoveTrack/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveTrack(int trackId, int playlistId)
        {
            try
            {
                var success = await _playlistService.RemoveTrackFromPlaylistAsync(trackId);
                if (success)
                {
                    TempData["Success"] = "Track removed successfully!";
                }
                else
                {
                    TempData["Error"] = "Track not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while removing the track: " + ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = playlistId });
        }

        // GET: Playlist/CreateMood
        public IActionResult CreateMood()
        {
            return View(new CreateMoodViewModel());
        }

        // POST: Playlist/CreateMood
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMood(CreateMoodViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _playlistService.CreateMoodAsync(model.Name);
                    TempData["Success"] = "Mood created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating the mood: " + ex.Message);
                }
            }

            return View(model);
        }
    }
}
