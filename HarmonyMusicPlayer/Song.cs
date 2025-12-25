using System;

namespace HarmonyMusicPlayer
{
    // Represents a single music track (Chapter 9: Data View)
    public class Song
    {
        public string FilePath { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public TimeSpan Duration { get; set; }

        // Helper to display song nicely in the ListBox
        public override string ToString()
        {
            return $"{Artist} - {Title} ({Duration:mm\\:ss})";
        }
    }
}