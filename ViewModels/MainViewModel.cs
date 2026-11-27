using System;
using System.Threading.Tasks;
using OverDriveXWpf.Core;

namespace OverDriveXWpf.ViewModels
{
    // Enum que representa cada sección disponible en el menú lateral
    public enum SectionType { Dashboard, Friends, Characters, Stats, Tournaments, Matchmaking, Credits, Settings }

    // MainViewModel es el "cerebro" de la ventana principal de la app.
    // Controla qué sección está activa, gestiona la navegación entre pantallas
    // y también se encarga de cerrar sesión.
    public class MainViewModel : BaseViewModel
    {
        // La vista actualmente mostrada en el área de contenido principal
        private object? _currentView;

        // Sección activa del menú (se usa para resaltar el botón activo en el sidebar)
        private SectionType _currentSection = SectionType.Dashboard;

        public object? CurrentView { get => _currentView; set => SetProperty(ref _currentView, value); }
        public SectionType CurrentSection { get => _currentSection; set => SetProperty(ref _currentSection, value); }

        // Instancias de cada ViewModel — se crean al arrancar y se reutilizan durante la sesión.
        // No se recrean cada vez que el usuario cambia de pantalla, así los datos persisten.
        public DashboardViewModel DashboardVM { get; } = new();
        public FriendsViewModel FriendsVM { get; } = new();
        public StatsViewModel StatsVM { get; } = new();
        public CharactersViewModel CharactersVM { get; } = new();
        public TournamentsViewModel TournamentsVM { get; } = new();
        public MatchmakingViewModel MatchmakingVM { get; } = new();
        public CreditsViewModel CreditsVM { get; } = new();
        public SettingsViewModel SettingsVM { get; } = new();

        // Comandos de navegación — cada uno al hacer click cambia la sección activa
        public RelayCommand NavigateDashboardCommand { get; }
        public RelayCommand NavigateFriendsCommand { get; }
        public RelayCommand NavigateCharactersCommand { get; }
        public RelayCommand NavigateStatsCommand { get; }
        public RelayCommand NavigateTournamentsCommand { get; }
        public RelayCommand NavigateMatchmakingCommand { get; }
        public RelayCommand NavigateCreditsCommand { get; }
        public RelayCommand NavigateSettingsCommand { get; }

        // Comando de cierre de sesión
        public RelayCommand LogoutCommand { get; }

        // Evento que escucha MainWindow para saber que hay que volver a la pantalla de login
        public event Action? RequestLogout;

        // Nombre del usuario para mostrarlo en el sidebar
        // Lee directamente de SessionManager que es quien lo guarda tras el login
        public string Username
        {
            get => SessionManager.Username ?? "Survivor";
            set
            {
                OnPropertyChanged(nameof(Username));
            }
        }

        // Propiedades booleanas que indica cuál sección está activa.
        // Se usan en MainWindow.xaml para cambiar el estilo del botón del menú seleccionado.
        public bool IsDashboard => CurrentSection == SectionType.Dashboard;
        public bool IsFriends => CurrentSection == SectionType.Friends;
        public bool IsCharacters => CurrentSection == SectionType.Characters;
        public bool IsStats => CurrentSection == SectionType.Stats;
        public bool IsTournaments => CurrentSection == SectionType.Tournaments;
        public bool IsMatchmaking => CurrentSection == SectionType.Matchmaking;
        public bool IsCredits => CurrentSection == SectionType.Credits;
        public bool IsSettings => CurrentSection == SectionType.Settings;

        public MainViewModel()
        {
            // Cada comando de navegación simplemente llama a NavigateTo con su sección
            NavigateDashboardCommand = new RelayCommand(_ => NavigateTo(SectionType.Dashboard));
            NavigateFriendsCommand = new RelayCommand(_ => NavigateTo(SectionType.Friends));
            NavigateCharactersCommand = new RelayCommand(_ => NavigateTo(SectionType.Characters));
            NavigateStatsCommand = new RelayCommand(_ => NavigateTo(SectionType.Stats));
            NavigateTournamentsCommand = new RelayCommand(_ => NavigateTo(SectionType.Tournaments));
            NavigateMatchmakingCommand = new RelayCommand(_ => NavigateTo(SectionType.Matchmaking));
            NavigateCreditsCommand = new RelayCommand(_ => NavigateTo(SectionType.Credits));
            NavigateSettingsCommand = new RelayCommand(_ => NavigateTo(SectionType.Settings));

            // Cuando el Dashboard pide buscar partida, navegamos automáticamente al Matchmaking
            DashboardVM.RequestMatchmaking += () => NavigateTo(SectionType.Matchmaking);

            // Cuando termina una partida, volvemos al Dashboard
            MatchmakingVM.MatchFinished += () => NavigateTo(SectionType.Dashboard);

            // El logout borra la sesión y avisa a la ventana para que vuelva al login
            LogoutCommand = new RelayCommand(_ =>
            {
                SessionManager.ClearSession();
                RequestLogout?.Invoke();
            });

            // Arrancamos siempre en el Dashboard
            NavigateTo(SectionType.Dashboard);
        }

        // Método central de navegación: cambia la sección activa y carga los datos necesarios
        private void NavigateTo(SectionType section)
        {
            CurrentSection = section;

            // Notificamos el cambio de todas las propiedades Is* para que el sidebar se actualice
            OnPropertyChanged(nameof(IsDashboard));
            OnPropertyChanged(nameof(IsFriends));
            OnPropertyChanged(nameof(IsCharacters));
            OnPropertyChanged(nameof(IsStats));
            OnPropertyChanged(nameof(IsTournaments));
            OnPropertyChanged(nameof(IsMatchmaking));
            OnPropertyChanged(nameof(IsCredits));
            OnPropertyChanged(nameof(IsSettings));

            // Asignamos el ViewModel correspondiente y cargamos datos si hace falta
            switch (section)
            {
                case SectionType.Dashboard:
                    CurrentView = DashboardVM;
                    _ = DashboardVM.LoadAsync();   // carga stats del usuario desde la API
                    break;
                case SectionType.Friends:
                    CurrentView = FriendsVM;
                    _ = FriendsVM.LoadAsync();     // carga la lista de amigos
                    break;
                case SectionType.Characters:
                    CurrentView = CharactersVM;    // los personajes no necesitan carga extra
                    break;
                case SectionType.Stats:
                    CurrentView = StatsVM;
                    _ = StatsVM.LoadAsync();       // carga el historial de partidas
                    break;
                case SectionType.Tournaments:
                    CurrentView = TournamentsVM;   // los torneos se cargan en su propio ViewModel
                    break;
                case SectionType.Matchmaking:
                    CurrentView = MatchmakingVM;
                    _ = MatchmakingVM.CheckCurrentStateAsync(); // comprueba si ya hay partida en curso
                    break;
                case SectionType.Credits:
                    CurrentView = CreditsVM;
                    break;
                case SectionType.Settings:
                    CurrentView = SettingsVM;
                    break;
            }
        }
    }
}
