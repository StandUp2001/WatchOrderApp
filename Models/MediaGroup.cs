using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace WatchOrderApp.Models
{
    public class MediaGroup
    {
        public string Name { get; set; } = string.Empty;
        public ObservableCollection<MediaItem> Items { get; set; } = [];

        public static MediaGroup Empty => new() { Name = "No Group" };
    }
}
