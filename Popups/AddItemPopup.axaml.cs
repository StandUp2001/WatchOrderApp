using Avalonia.Controls;
using Avalonia.Interactivity;
using WatchOrderApp.ViewModels;

namespace WatchOrderApp.Popups;

public enum AddItemMode
{
    Movie,
    Group
}

public partial class AddItemPopup : Window
{
    public MainViewModel ViewModel { get; }
    public AddItemMode Mode { get; }

    public string WindowTitle => Mode == AddItemMode.Movie ? "Add Movie by IMDb ID" : "Add Group";
    public string Watermark => Mode == AddItemMode.Movie ? "Enter IMDb ID" : "Enter Group Name";

    public AddItemPopup() : this(null!, AddItemMode.Movie)
    {
    }
    public AddItemPopup(MainViewModel viewModel, AddItemMode mode)
    {
        InitializeComponent();
        ViewModel = viewModel;
        Mode = mode;

        DataContext = this;
    }

    private async void Confirm_Click(object? sender, RoutedEventArgs e)
    {
        var input = InputTextBox.Text?.Trim();
        if (string.IsNullOrWhiteSpace(input)) return;

        switch (Mode)
        {
            case AddItemMode.Movie:
                await ViewModel.AddNewMovieFromImdbIdAsync(input);
                break;
            case AddItemMode.Group:
                ViewModel.AddNewGroup(input);
                break;
        }

        Close();
    }
}
