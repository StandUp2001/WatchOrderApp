using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using WatchOrderApp.Popups;
using WatchOrderApp.ViewModels;

namespace WatchOrderApp.Views;

public partial class MoviesPanel : UserControl
{
    private int _moviesPerRow = 3;

    public MoviesPanel()
    {
        InitializeComponent();

        // Recalculate MovieCardWidth on resize
        this.GetObservable<Rect>(BoundsProperty).Subscribe(_ =>
        {
            RaisePropertyChanged(nameof(MovieCardWidth));
        });
    }

    public double MovieCardWidth
    {
        get
        {
            if (this == null || _moviesPerRow == 0) return 150;

            double panelWidth = this.Bounds.Width;

            // Total horizontal margin between cards
            double cardMargin = 10; // Margin per side (from your Border)
            double totalMargin = cardMargin * 2 * _moviesPerRow;

            // Optional: account for internal padding in WrapPanel or ScrollViewer
            double internalPadding = 20; // from ScrollViewer.Margin = 20

            double availableWidth = panelWidth - totalMargin - internalPadding;
            double width = availableWidth / _moviesPerRow;

            // Minimum width
            return Math.Max(width, 100);
        }
    }

    private void MoviesPerRow_ComboChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox combo && combo.SelectedItem is ComboBoxItem item)
        {
            if (int.TryParse(item.Content?.ToString(), out int value))
            {
                _moviesPerRow = Math.Clamp(value, 1, 5);
                RaisePropertyChanged(nameof(MovieCardWidth));
            }
        }
    }

    private async void AddFromImdb_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            var popup = new AddItemPopup(vm, AddItemMode.Movie);
            if (this.GetVisualRoot() is Window window)
                await popup.ShowDialog(window);
        }
    }

    // --- ReactiveUI helpers ---
    public new event PropertyChangedEventHandler? PropertyChanged;
    public void RaisePropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
