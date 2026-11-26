using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    public class FriendsViewModel : BaseViewModel
    {
        private bool _isLoading;
        private string? _errorMessage;
        private string? _successMessage;
        private string _newFriendUsername = "";
        private bool _showAddDialog;

        public bool IsLoading { get => _isLoading; set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(IsNotLoading)); } }
        public bool IsNotLoading => !_isLoading;
        public string? ErrorMessage { get => _errorMessage; set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
        public string? SuccessMessage { get => _successMessage; set { SetProperty(ref _successMessage, value); OnPropertyChanged(nameof(HasSuccess)); } }
        public bool HasError => !string.IsNullOrEmpty(_errorMessage);
        public bool HasSuccess => !string.IsNullOrEmpty(_successMessage);
        public string NewFriendUsername { get => _newFriendUsername; set => SetProperty(ref _newFriendUsername, value); }
        public bool ShowAddDialog { get => _showAddDialog; set => SetProperty(ref _showAddDialog, value); }

        public ObservableCollection<Friend> FriendsList { get; } = new();
        public ObservableCollection<PendingRequest> PendingRequests { get; } = new();

        public RelayCommand LoadCommand { get; }
        public RelayCommand OpenAddDialogCommand { get; }
        public RelayCommand SendRequestCommand { get; }
        public RelayCommand AcceptCommand { get; }
        public RelayCommand RejectCommand { get; }
        public RelayCommand CloseDialogCommand { get; }

        public FriendsViewModel()
        {
            LoadCommand = new RelayCommand(_ => _ = LoadAsync());
            OpenAddDialogCommand = new RelayCommand(_ => ShowAddDialog = true);
            CloseDialogCommand = new RelayCommand(_ => { ShowAddDialog = false; NewFriendUsername = ""; });
            SendRequestCommand = new RelayCommand(_ => _ = SendRequestAsync());
            AcceptCommand = new RelayCommand(param => _ = AcceptRequestAsync(param?.ToString() ?? ""));
            RejectCommand = new RelayCommand(param => _ = RejectRequestAsync(param?.ToString() ?? ""));
        }

        public async Task LoadAsync()
        {
            IsLoading = true;
            ErrorMessage = null;
            try
            {
                var friends = await ApiClient.GetAsync<System.Collections.Generic.List<Friend>>("friends/list");
                var pending = await ApiClient.GetAsync<System.Collections.Generic.List<PendingRequest>>("friends/pending");

                FriendsList.Clear();
                if (friends != null) foreach (var f in friends) FriendsList.Add(f);

                PendingRequests.Clear();
                if (pending != null) foreach (var p in pending) PendingRequests.Add(p);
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

        private async Task SendRequestAsync()
        {
            if (string.IsNullOrWhiteSpace(NewFriendUsername)) return;
            var (success, _, error) = await ApiClient.PostAsync<GeneralResponse>("friends/request",
                new AddFriendRequest { username = NewFriendUsername });

            ShowAddDialog = false;
            NewFriendUsername = "";
            if (success)
                SuccessMessage = "Solicitud enviada";
            else
                ErrorMessage = error ?? "Error al enviar solicitud";

            await ClearMessagesAfterDelay();
        }

        private async Task AcceptRequestAsync(string requestId)
        {
            var (success, _, error) = await ApiClient.PostAsync<GeneralResponse>("friends/accept",
                new FriendActionRequest { request_id = requestId });
            if (success)
            {
                SuccessMessage = "Solicitud aceptada";
                await LoadAsync();
            }
            else ErrorMessage = error;
            await ClearMessagesAfterDelay();
        }

        private async Task RejectRequestAsync(string requestId)
        {
            var (success, _, error) = await ApiClient.PostAsync<GeneralResponse>("friends/reject",
                new FriendActionRequest { request_id = requestId });
            if (success)
            {
                SuccessMessage = "Solicitud rechazada";
                await LoadAsync();
            }
            else ErrorMessage = error;
            await ClearMessagesAfterDelay();
        }

        private async Task ClearMessagesAfterDelay()
        {
            await Task.Delay(3000);
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }
}
