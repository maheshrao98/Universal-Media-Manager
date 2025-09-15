namespace MediaBrowser.Models;

public class MediaFile
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Thumbnail { get; set; } = string.Empty; // Could be a path or a Bitmap
}
