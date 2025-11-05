namespace WatchOrderApp.Models
{
    public class MediaItem
    {
        public string ImdbId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        public int Order { get; set; }

        public static MediaItem Empty => new();
    }
}
