using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    public class StatsViewModel : BaseViewModel
    {
        private bool _isLoading;
        private string? _errorMessage;
        private GlobalStatsSummary? _globalStats;
        public bool IsLoading { get => _isLoading; set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(ShowContent)); } }
        public string? ErrorMessage { get => _errorMessage; set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
        public bool HasError => !string.IsNullOrEmpty(_errorMessage);
        public bool ShowContent => !IsLoading && _globalStats != null;

        public GlobalStatsSummary? GlobalStats { get => _globalStats; set { SetProperty(ref _globalStats, value); OnPropertyChanged(nameof(ShowContent)); OnPropertyChanged(nameof(WinRate)); } }
        public ObservableCollection<GameStatSummary> GameStats { get; } = new();
        public string WinRate => GlobalStats?.total_matches > 0
            ? $"{GlobalStats.total_wins * 100 / GlobalStats.total_matches}%"
            : "0%";

        public RelayCommand LoadCommand { get; }

        public StatsViewModel()
        {
            LoadCommand = new RelayCommand(_ => _ = LoadAsync());
        }

        public async Task LoadAsync()
        {
            IsLoading = true;
            ErrorMessage = null;
            try
            {
                var userId = Core.SessionManager.UserId ?? "";
                var result = await ApiClient.GetAsync<StatsResponse>($"stats/{userId}");
                if (result != null)
                {
                    GlobalStats = result.global;
                    GameStats.Clear();
                    foreach (var gs in result.game_stats)
                        GameStats.Add(gs);
                }
                else
                {
                    ErrorMessage = "No se pudieron cargar las estadísticas";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
