using System.Collections.Generic;

namespace MediaBrowser.Models;

public class MediaFolder
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Thumbnail { get; set; } = string.Empty;
    public List<MediaFile> Files { get; set; } = new();
}
