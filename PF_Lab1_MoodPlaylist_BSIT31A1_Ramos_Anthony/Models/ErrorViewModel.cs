using MoodPlaylist.SQLite.Repository;
using MoodPlaylist.SQLite.Repository.Models;

namespace PF_Lab1_MoodPlaylist_BSIT31A1_Ramos_Anthony.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
