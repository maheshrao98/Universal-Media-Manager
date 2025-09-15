using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace MediaBrowser.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private bool _isGalleryView = true;

    public ObservableCollection<FolderViewModel> Folders { get; set; } = new();
    public ObservableCollection<FileViewModel> AllFiles { get; set; } = new();

    public bool IsGalleryView
    {
        get => _isGalleryView;
        set
        {
            if (_isGalleryView != value)
            {
                _isGalleryView = value;
                OnPropertyChanged();
            }
        }
    }

    public void LoadFromFolder(string path)
    {
        Folders.Clear();
        AllFiles.Clear();

        if (!Directory.Exists(path))
            return;

        var rootFolder = new FolderViewModel { Name = Path.GetFileName(path) };

        foreach (var file in Directory.GetFiles(path))
        {
            var fileVm = new FileViewModel { Name = Path.GetFileName(file), Path = file };
            rootFolder.Files.Add(fileVm);
            AllFiles.Add(fileVm);
        }

        Folders.Add(rootFolder);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
