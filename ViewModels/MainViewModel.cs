using Avalonia.Controls;
using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using WatchOrderApp.Models;
using WatchOrderApp.Services;

namespace WatchOrderApp.ViewModels
{
    public class MainViewModel : ReactiveObject
    {
        private ObservableCollection<MediaGroup> _groups = [];
        public ObservableCollection<MediaGroup> Groups
        {
            get => _groups;
            set => this.RaiseAndSetIfChanged(ref _groups, value);
        }

        private MediaGroup _selectedGroup = MediaGroup.Empty;
        public MediaGroup SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedGroup, value);
                this.RaisePropertyChanged(nameof(CurrentItems));
            }
        }

        public ObservableCollection<MediaItem> CurrentItems => SelectedGroup?.Items ?? [];

        private MediaItem _selectedItem = MediaItem.Empty;
        public MediaItem SelectedItem
        {
            get => _selectedItem;
            set => this.RaiseAndSetIfChanged(ref _selectedItem, value);
        }

        public MainViewModel()
        {
            LoadWatchlist();
            SelectedGroup = MediaGroup.Empty;
            SelectedItem = MediaItem.Empty;

            DeleteGroupCommand = ReactiveCommand.Create<MediaGroup>(DeleteGroup);
            DeleteItemCommand = ReactiveCommand.Create<MediaItem>(DeleteItem);
        }

        private void LoadWatchlist()
        {
            if (!File.Exists("watchlist.json"))
            {
                Groups = [];
                return;
            }

            var json = File.ReadAllText("watchlist.json");
            var loadedGroups = JsonConvert.DeserializeObject<ObservableCollection<MediaGroup>>(json);
            Groups = loadedGroups ?? [];
        }



        public ReactiveCommand<MediaGroup, Unit> DeleteGroupCommand { get; }
        private void DeleteGroup(MediaGroup group)
        {
            if (group != null)
            {
                Groups.Remove(group);
                if (SelectedGroup == group)
                    SelectedGroup = Groups.FirstOrDefault() ?? MediaGroup.Empty;
            }
        }

        public ReactiveCommand<MediaItem, Unit> DeleteItemCommand { get; }
        private void DeleteItem(MediaItem item)
        {
            if (item == null || SelectedGroup == null || !SelectedGroup.Items.Contains(item)) return;

            SelectedGroup.Items.Remove(item);
            if (SelectedItem == item)
                SelectedItem = SelectedGroup.Items.FirstOrDefault() ?? MediaItem.Empty;
        }

        public void AddNewGroup(string groupName)
        {
            var newGroup = new MediaGroup { Name = groupName };
            Groups.Add(newGroup);
            SelectedGroup = newGroup;
        }

        private readonly OmdbApiService _omdbApiService = new();

        public async Task AddNewMovieFromImdbIdAsync(string imdbId)
        {
            var item = await _omdbApiService.GetMediaItemFromImdbIdAsync(imdbId);
            if (item != null && SelectedGroup != null)
            {
                item.Order = SelectedGroup.Items.Count + 1;
                SelectedGroup.Items.Add(item);
            }
        }
    }
}
