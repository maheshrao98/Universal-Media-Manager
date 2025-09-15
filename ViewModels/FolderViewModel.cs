using System.Collections.ObjectModel;

namespace MediaBrowser.ViewModels;

public class FolderViewModel
{
    public string Name { get; set; } = string.Empty;
    public ObservableCollection<FileViewModel> Files { get; set; } = new();
}
