using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using MediaBrowser.ViewModels;

namespace MediaBrowser;

public partial class MainWindow : Window
{
    private MainViewModel ViewModel => (MainViewModel)DataContext;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();

        ImportButton.Click += ImportFolder_Click;
        ToggleViewButton.Click += ToggleView_Click;
    }

    private async void ImportFolder_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select a Folder" };

        var folder = await dialog.ShowAsync(this);
        if (!string.IsNullOrEmpty(folder))
        {
            ViewModel.LoadFromFolder(folder);
            RefreshGallery();
        }
    }

    private void ToggleView_Click(object? sender, RoutedEventArgs e)
    {
        ViewModel.IsGalleryView = !ViewModel.IsGalleryView;
        RefreshGallery();
    }

    private void RefreshGallery()
    {
        if (ViewModel.IsGalleryView)
        {
            GalleryScroll.IsVisible = true;
            FolderTree.IsVisible = false;

            GalleryPanel.Children.Clear();

            foreach (var file in ViewModel.AllFiles)
            {
                var image = new Image
                {
                    Source = new Bitmap(file.Path),
                    Width = 100,
                    Height = 100,
                    Margin = new Thickness(5),
                };
                GalleryPanel.Children.Add(image);
            }
        }
        else
        {
            GalleryScroll.IsVisible = false;
            FolderTree.IsVisible = true;
        }
    }
}
