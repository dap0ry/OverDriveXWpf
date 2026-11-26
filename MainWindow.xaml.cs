using System.Windows;
using System.Windows.Input;
using OverDriveXWpf.ViewModels;

namespace OverDriveXWpf
{
    // Code-behind de la ventana principal de la aplicación.
    // En MVVM el code-behind se mantiene lo más vacío posible: solo inicialización y
    // cosas que WPF no puede hacer con bindings puros (como abrir/cerrar ventanas).
    public partial class MainWindow : Window
    {
        // Guardamos referencia al ViewModel para poder suscribirnos a sus eventos
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();  // carga el XAML y construye los controles

            // Creamos el ViewModel y lo asignamos como DataContext para que los bindings funcionen
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Nos suscribimos al evento de logout para saber cuándo volver al login
            _viewModel.RequestLogout += OnLogout;
        }

        // Se ejecuta cuando el usuario hace click en "Cerrar sesión".
        // Abrimos de nuevo la pantalla de login y cerramos esta ventana.
        private void OnLogout()
        {
            var loginView = new Views.LoginView();
            loginView.Show();
            Close();
        }
    }
}