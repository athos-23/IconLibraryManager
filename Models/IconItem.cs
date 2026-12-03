using System;
using System.Collections.Generic;

namespace IconLibraryManager.Models
{
    public class IconItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int ResourceId { get; set; }
        public string OriginalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string OriginalFormat { get; set; } = string.Empty;
        public int OriginalWidth { get; set; }
        public int OriginalHeight { get; set; }
        public long FileSize { get; set; }
        public bool HasTransparency { get; set; }
        public List<int> AvailableResolutions { get; set; } = new();
        public DateTime ImportDate { get; set; } = DateTime.Now;
        public string ConvertedFilePath { get; set; } = string.Empty;
    }
}