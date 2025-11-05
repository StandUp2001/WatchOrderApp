using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WatchOrderApp.Popups;
using WatchOrderApp.ViewModels;

namespace WatchOrderApp;

public partial class MainWindow : Window
{
    private bool _isDark = true;

    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => DataContext as MainViewModel ?? new MainViewModel();

    private async void AddGroup_Click(object? sender, RoutedEventArgs e)
    {
        if (ViewModel == null) return;
        var popup = new AddItemPopup(ViewModel, AddItemMode.Group);
        await popup.ShowDialog(this);
    }

    private void ToggleTheme_Click(object? sender, RoutedEventArgs e)
    {
        _isDark = !_isDark;
        if (Application.Current is App app)
            app.SetTheme(_isDark);
    }

}
