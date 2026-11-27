using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    public class GameSelectionItem : BaseViewModel
    {
        private bool _isSelected;
        public string Name { get; set; } = "";
        public string Slug { get; set; } = "";
        public string ImagePath { get; set; } = "";
        
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }

    public class MatchmakingViewModel : BaseViewModel
    {
        private bool _isSelecting = true;
        private bool _isSearching;
        private bool _isVersus;
        private MatchmakingStatusResponse? _currentMatch;
        private string _timerText = "15:00";
        private int _timeRemaining;
        private DispatcherTimer? _searchTimer;
        private DispatcherTimer? _versusTimer;
        
        public bool IsSelecting { get => _isSelecting; set { SetProperty(ref _isSelecting, value); OnPropertyChanged(nameof(ShowGameSelector)); } }
        public bool IsSearching { get => _isSearching; set { SetProperty(ref _isSearching, value); OnPropertyChanged(nameof(ShowSearching)); } }
        public bool IsVersus { get => _isVersus; set { SetProperty(ref _isVersus, value); OnPropertyChanged(nameof(ShowVersus)); } }

        public bool ShowGameSelector => IsSelecting && !IsSearching && !IsVersus;
        public bool ShowSearching => IsSearching && !IsVersus;
        public bool ShowVersus => IsVersus;

        public MatchmakingStatusResponse? CurrentMatch { get => _currentMatch; set => SetProperty(ref _currentMatch, value); }
        public string TimerText { get => _timerText; set => SetProperty(ref _timerText, value); }

        public ObservableCollection<GameSelectionItem> Games { get; } = new ObservableCollection<GameSelectionItem>();
        public string Username => Core.SessionManager.Username ?? "Player 1";

        public RelayCommand StartSearchCommand { get; }
        public RelayCommand CancelSearchCommand { get; }
        public RelayCommand ReportResultCommand { get; }
        public RelayCommand ToggleGameCommand { get; }
        
        public event Action? MatchFinished;

        public MatchmakingViewModel()
        {
            LoadGames();

            StartSearchCommand = new RelayCommand(_ => _ = StartSearchAsync());
            CancelSearchCommand = new RelayCommand(_ => _ = CancelSearchAsync());
            ReportResultCommand = new RelayCommand(res => _ = ReportResultAsync(res as string));
            ToggleGameCommand = new RelayCommand(game => { var g = game as GameSelectionItem; if (g != null) g.IsSelected = !g.IsSelected; });
        }

        private void LoadGames()
        {
            Games.Add(new GameSelectionItem { Name = "STREET FIGHTER 6", Slug = "street-fighter-6", ImagePath = "/Images/streetFigfhter6.jpg", IsSelected = true });
            Games.Add(new GameSelectionItem { Name = "TEKKEN 8", Slug = "tekken-8", ImagePath = "/Images/tekken8Wallpaper.jpg", IsSelected = true });
            Games.Add(new GameSelectionItem { Name = "DB FIGHTER Z", Slug = "dragon-ball-fighterz", ImagePath = "/Images/fighterZWallpaper.jpg", IsSelected = true });
            Games.Add(new GameSelectionItem { Name = "GUILTY GEAR STRIVE", Slug = "guilty-gear-strive", ImagePath = "/Images/guiltyGearWallpaper.png", IsSelected = true });
        }

        private async Task StartSearchAsync()
        {
            var selectedGames = Games.Where(g => g.IsSelected).Select(g => g.Slug).ToList();
            if (selectedGames.Count == 0)
            {
                // In a real app we would use a proper dialog
                System.Windows.MessageBox.Show("Por favor, selecciona al menos un juego.", "Aviso");
                return;
            }

            var request = new MatchmakingJoinRequest { games = selectedGames };
            var result = await ApiClient.PostAsync<MatchmakingBaseResponse>("matchmaking/join", request);
            
            if (result.Success)
            {
                IsSelecting = false;
                IsSearching = true;
                IsVersus = false;
                StartPolling();
            }
            else
            {
                System.Windows.MessageBox.Show(result.Error ?? "Error al buscar partida.", "Error");
            }
        }

        private async Task CancelSearchAsync()
        {
            await ApiClient.PostAsync<MatchmakingBaseResponse>("matchmaking/cancel", new { });
            StopPolling();
            IsSearching = false;
            IsVersus = false;
            IsSelecting = true;
        }

        private void StartPolling()
        {
            StopPolling();
            _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            _searchTimer.Tick += async (s, e) => await CheckSearchStatusAsync();
            _searchTimer.Start();
        }

        private void StopPolling()
        {
            _searchTimer?.Stop();
            _searchTimer = null;
        }

        public async Task CheckCurrentStateAsync()
        {
            StopPolling();
            try
            {
                var response = await ApiClient.GetAsync<MatchmakingStatusResponse>("matchmaking/status");
                if (response == null) { ResetToSelection(); return; }

                if (response.status == "match_found")
                {
                    SetupMatch(response);
                }
                else if (response.status == "in_queue")
                {
                    IsSelecting = false;
                    IsSearching = true;
                    IsVersus = false;
                    StartPolling();
                }
                else
                {
                    ResetToSelection();
                }
            }
            catch
            {
                ResetToSelection();
            }
        }

        private async Task CheckSearchStatusAsync()
        {
            try
            {
                var response = await ApiClient.GetAsync<MatchmakingStatusResponse>("matchmaking/status");
                if (response == null) return;

                if (response.status == "match_found")
                {
                    SetupMatch(response);
                }
                else if (response.status == "in_queue")
                {
                    // Todavia buscando
                }
                else
                {
                    // Cancelado o no en cola
                    ResetToSelection();
                }
            }
            catch
            {
                 // Ignore errors during polling
            }
        }

        private void ResetToSelection()
        {
            StopPolling();
            _versusTimer?.Stop();
            IsSearching = false;
            IsVersus = false;
            IsSelecting = true;
            CurrentMatch = null;
        }

        private void SetupMatch(MatchmakingStatusResponse response)
        {
            StopPolling();
            CurrentMatch = response;
            
            if (string.IsNullOrEmpty(CurrentMatch.player_full))
            {
                var userFullChar = Core.SessionManager.UserFullChar;
                var userAvatar = Core.SessionManager.AvatarUrl;
                CurrentMatch.player_full = !string.IsNullOrEmpty(userFullChar) ? userFullChar : userAvatar;
            }

            if (string.IsNullOrEmpty(CurrentMatch.opponent_full))
            {
                CurrentMatch.opponent_full = CurrentMatch.opponent_avatar;
            }

            IsSearching = false;
            IsSelecting = false;
            IsVersus = true;
            
            // Only start timer if not already running to avoid resets on re-navigation
            if (_versusTimer == null || !_versusTimer.IsEnabled)
            {
                StartVersusTimer(15 * 60);
            }
        }

        private void StartVersusTimer(int seconds)
        {
            _timeRemaining = seconds;
            UpdateTimerText();
            _versusTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _versusTimer.Tick += (s, e) =>
            {
                _timeRemaining--;
                UpdateTimerText();
                if (_timeRemaining <= 0)
                {
                    _versusTimer.Stop();
                }
            };
            _versusTimer.Start();
        }

        private void UpdateTimerText()
        {
            int minutes = _timeRemaining / 60;
            int seconds = _timeRemaining % 60;
            TimerText = $"{minutes:00}:{seconds:00}";
        }

        private async Task ReportResultAsync(string? result) // "win" o "loss"
        {
            if (string.IsNullOrEmpty(result) || CurrentMatch == null) return;

            var confirmResult = System.Windows.MessageBox.Show(
                $"¿Confirmas tu {(result == "win" ? "VICTORIA" : "DERROTA")}?", 
                "Confirmar Resultado", 
                System.Windows.MessageBoxButton.YesNo);
                
            if (confirmResult != System.Windows.MessageBoxResult.Yes) return;

            var req = new MatchmakingReportRequest { match_id = CurrentMatch.match_id ?? "", result = result };
            var response = await ApiClient.PostAsync<MatchmakingBaseResponse>("matchmaking/report", req);

            if (response.Success)
            {
                if (response.Data?.status == "success")
                {
                    System.Windows.MessageBox.Show("¡Resultado enviado y procesado con éxito!", "Éxito");
                    FinishMatch();
                }
                else if (response.Data?.status == "disputed")
                {
                    System.Windows.MessageBox.Show("Disputa: Los reportes no coinciden.", "Disputa");
                    FinishMatch();
                }
                else
                {
                    System.Windows.MessageBox.Show(response.Data?.msg ?? "Error desconocido", "Error");
                }
            }
            else
            {
                System.Windows.MessageBox.Show(response.Error ?? "Error de conexión", "Error");
            }
        }

        private void FinishMatch()
        {
            ResetToSelection();
            MatchFinished?.Invoke();
        }
    }
}
