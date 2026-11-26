using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    public class CharactersViewModel : BaseViewModel
    {
        private int _selectedGameIndex;
        private Character? _selectedCharacter;
        private bool _isSaving;
        private string? _feedbackMessage;
        private bool _feedbackIsSuccess;

        public ObservableCollection<GameRoster> Rosters { get; } = new();

        public int SelectedGameIndex
        {
            get => _selectedGameIndex;
            set
            {
                SetProperty(ref _selectedGameIndex, value);
                OnPropertyChanged(nameof(ActiveRoster));
                SelectedCharacter = null;
            }
        }

        public GameRoster? ActiveRoster => Rosters.Count > _selectedGameIndex ? Rosters[_selectedGameIndex] : null;

        public Character? SelectedCharacter
        {
            get => _selectedCharacter;
            set { SetProperty(ref _selectedCharacter, value); OnPropertyChanged(nameof(HasSelectedCharacter)); }
        }
        public bool HasSelectedCharacter => _selectedCharacter != null;

        public bool IsSaving { get => _isSaving; set { SetProperty(ref _isSaving, value); OnPropertyChanged(nameof(IsNotSaving)); } }
        public bool IsNotSaving => !_isSaving;

        public string? FeedbackMessage { get => _feedbackMessage; set { SetProperty(ref _feedbackMessage, value); OnPropertyChanged(nameof(HasFeedback)); } }
        public bool HasFeedback => !string.IsNullOrEmpty(_feedbackMessage);
        public bool FeedbackIsSuccess { get => _feedbackIsSuccess; set => SetProperty(ref _feedbackIsSuccess, value); }

        public RelayCommand SelectGameCommand { get; }
        public RelayCommand SelectCharacterCommand { get; }
        public RelayCommand SaveAvatarCommand { get; }

        public CharactersViewModel()
        {
            foreach (var roster in CharacterData.Rosters)
                Rosters.Add(roster);

            SelectGameCommand = new RelayCommand(param =>
            {
                if (param is int idx) SelectedGameIndex = idx;
            });
            SelectCharacterCommand = new RelayCommand(param =>
            {
                if (param is Character c) SelectedCharacter = c;
            });
            SaveAvatarCommand = new RelayCommand(_ => _ = SaveAvatarAsync(), _ => HasSelectedCharacter && !IsSaving);
        }

        private async Task SaveAvatarAsync()
        {
            if (SelectedCharacter == null) return;
            IsSaving = true;
            FeedbackMessage = null;
            try
            {
                var (success, _, error) = await ApiClient.PostAsync<object>("user/avatar",
                    new UpdateAvatarRequest
                    {
                        avatar_url = SelectedCharacter.Icon,
                        full_char_url = SelectedCharacter.Image
                    });
                FeedbackIsSuccess = success;
                FeedbackMessage = success ? "¡Avatar actualizado con éxito!" : (error ?? "Error al guardar");
                await Task.Delay(3000);
                FeedbackMessage = null;
            }
            catch (Exception ex)
            {
                FeedbackIsSuccess = false;
                FeedbackMessage = "Error: " + ex.Message;
            }
            finally
            {
                IsSaving = false;
            }
        }
    }
}
