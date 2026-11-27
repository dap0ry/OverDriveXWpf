using System.Windows;
using System.Windows.Input;
using OverDriveXWpf.ViewModels;

namespace OverDriveXWpf.Views
{
    // Code-behind de LoginView: solo lo imprescindible para lo que los bindings de XAML no pueden hacer.
    // En este caso: manejar el PasswordBox (que no soporta binding directo por seguridad en WPF),
    // la navegación entre ventanas, y el arrastre de la ventana sin borde.
    public partial class LoginView : Window
    {
        private LoginViewModel _viewModel;

        public LoginView()
        {
            InitializeComponent();  // construye los controles del XAML

            // Creamos el ViewModel y lo enlazamos como DataContext
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;

            // Cuando el login sea exitoso, abrimos la ventana principal y cerramos esta
            _viewModel.LoginSuccess += OnLoginSuccess;

            // Cuando el usuario pulse "Regístrate aquí", abrimos la ventana de registro
            _viewModel.NavigateToRegister += OpenRegister;
        }

        // Login correcto: abrimos MainWindow y cerramos el login
        private void OnLoginSuccess()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        // Abrimos el registro como diálogo modal (bloquea el login mientras está abierto)
        private void OpenRegister()
        {
            var registerView = new RegisterView();
            registerView.ShowDialog();
        }

        // WPF no permite hacer binding de PasswordBox.Password directamente por razones de seguridad,
        // así que lo actualizamos manualmente en el ViewModel cada vez que el usuario escribe.
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }

        // Permite arrastrar la ventana haciendo click en el área del encabezado
        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        // Botón ✕ de la esquina: cierra la aplicación
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
