using System;
using System.Windows.Input;

namespace OverDriveXWpf.Core
{
    // RelayCommand es la clase que conecta los botones de la UI con la lógica del ViewModel.
    // En WPF no ponemos código en los botones directamente, sino que usamos comandos.
    // Esta clase implementa ICommand, que es lo que WPF espera para el binding de comandos.
    public class RelayCommand : ICommand
    {
        // La acción que se ejecuta cuando el usuario hace click
        private readonly Action<object?> _execute;

        // Función opcional que decide si el comando está habilitado o no.
        // Si devuelve false, el botón se desactiva automáticamente.
        private readonly Func<object?, bool>? _canExecute;

        // Constructor principal: recibe la acción y opcionalmente la condición de habilitación
        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Sobrecarga cómoda para cuando no necesitamos el parámetro del comando
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
            : this(_ => execute(), canExecute == null ? null : _ => canExecute())
        {
        }

        // WPF se suscribe a este evento para saber cuándo re-evaluar si los comandos están activos.
        // CommandManager.RequerySuggested se dispara automáticamente en muchas interacciones de UI.
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        // Si no hay condición definida, el comando siempre está habilitado
        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);

        // Ejecuta la acción del comando
        public void Execute(object? parameter) => _execute(parameter);

        // Forzar a WPF a re-evaluar CanExecute en todos los comandos (útil para lockout)
        public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
    }
}
