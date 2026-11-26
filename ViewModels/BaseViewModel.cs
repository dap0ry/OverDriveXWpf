using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OverDriveXWpf.ViewModels
{
    // BaseViewModel es la clase de la que heredan todos los ViewModels de la aplicación.
    // Su función es implementar INotifyPropertyChanged, el mecanismo que hace que la UI
    // se actualice automáticamente cuando cambia un dato en el ViewModel.
    // Sin esto, si cambiamos una propiedad en código, la pantalla no lo reflejaría.
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        // Evento que WPF escucha para saber que una propiedad ha cambiado y actualizar la UI
        public event PropertyChangedEventHandler? PropertyChanged;

        // Notifica a WPF que la propiedad con ese nombre ha cambiado.
        // [CallerMemberName] rellena automáticamente el nombre del método/propiedad que llama.
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Método de conveniencia que combina actualizar el valor y notificar el cambio.
        // Devuelve true si el valor realmente cambió (evita notificaciones innecesarias).
        // Uso típico en una propiedad: set => SetProperty(ref _campo, value)
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            // Si el valor es el mismo, no hacemos nada (optimización para evitar rebinds)
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }
}
