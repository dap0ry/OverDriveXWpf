using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private bool _isLoading;
        private string? _errorMessage;
        private DashboardResponse? _data;

        public bool IsLoading { get => _isLoading; set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(ShowContent)); } }
        public string? ErrorMessage { get => _errorMessage; set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
        public bool HasError => !string.IsNullOrEmpty(_errorMessage);
        public bool ShowContent => !IsLoading && _data != null && !HasError;

        public DashboardResponse? Data { get => _data; set { SetProperty(ref _data, value); OnPropertyChanged(nameof(ShowContent)); } }

        public RelayCommand LoadCommand { get; }
        public event Action? RequestMatchmaking;

        public RelayCommand MatchmakingCommand { get; }

        public DashboardViewModel()
        {
            LoadCommand = new RelayCommand(_ => _ = LoadAsync());
            MatchmakingCommand = new RelayCommand(_ => RequestMatchmaking?.Invoke());

            // Dispara la carga autom�ticamente al crear el ViewModel
            // _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            IsLoading = true;
            ErrorMessage = null;
            try
            {
                var userId = Core.SessionManager.UserId ?? "";
                var result = await ApiClient.GetAsync<DashboardResponse>($"dashboard/{userId}");
                if (result != null)
                    Data = result;
                else
                    ErrorMessage = "No se pudo cargar el dashboard";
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
