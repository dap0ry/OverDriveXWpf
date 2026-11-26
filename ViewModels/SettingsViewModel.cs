using System.Linq;
using System.Windows;

namespace OverDriveXWpf.ViewModels
{
    // SettingsViewModel gestiona las opciones de configuración de la aplicación.
    // Por ahora incluye el modo pantalla completa y la activación del sonido.
    public class SettingsViewModel : BaseViewModel
    {
        private bool _isFullscreen;
        private bool _soundEnabled = true;

        // Al cambiar IsFullscreen desde el toggle de la UI, aplicamos el cambio directamente
        // sobre la ventana principal en tiempo real, sin necesidad de reiniciar nada.
        public bool IsFullscreen
        {
            get => _isFullscreen;
            set
            {
                if (SetProperty(ref _isFullscreen, value))
                {
                    // Buscamos la instancia de MainWindow entre todas las ventanas abiertas.
                    // No podemos usar Application.Current.MainWindow directamente porque
                    // LoginView fue el primer Window en abrirse y WPF la trata como MainWindow.
                    var window = System.Windows.Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                    if (window == null) return;

                    if (value)
                    {
                        // Modo pantalla completa: quitamos el borde y maximizamos
                        window.WindowStyle = WindowStyle.None;
                        window.ResizeMode = ResizeMode.NoResize;
                        window.WindowState = WindowState.Maximized;
                    }
                    else
                    {
                        // Modo ventana normal: restauramos el borde y el tamaño original
                        window.WindowStyle = WindowStyle.SingleBorderWindow;
                        window.ResizeMode = ResizeMode.CanResize;
                        window.WindowState = WindowState.Normal;
                    }
                }
            }
        }

        // Opción para activar/desactivar el sonido (la lógica de audio se implementará más adelante)
        public bool SoundEnabled
        {
            get => _soundEnabled;
            set => SetProperty(ref _soundEnabled, value);
        }
    }
}
