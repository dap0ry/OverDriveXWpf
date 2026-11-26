using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    // RegisterViewModel gestiona el formulario de registro de dos pasos:
    //   Paso 1 → el usuario introduce sus datos y se envía un código al email
    //   Paso 2 → el usuario introduce el código recibido para verificar su cuenta
    // Una vez verificado, se redirige automáticamente al login.
    public class RegisterViewModel : BaseViewModel
    {
        // ── Campos del paso 1 (formulario de registro) ────────────────────────────
        private string _username = "";
        private string _email = "";
        private string _password = "";
        private string _confirmPassword = "";

        // ── Campos del paso 2 (verificación por email) ────────────────────────────
        private string _verificationCode = "";
        private int _timerSeconds = 120;  // el código expira a los 2 minutos

        // Token de cancelación para poder parar el timer si el usuario reenvía el código
        private CancellationTokenSource? _timerCts;

        private bool _showVerificationStep;
        private bool _isLoading;
        private string _errorMessage = "";
        private string _successMessage = "";

        // Propiedades enlazadas a los campos del formulario
        public string Username { get => _username; set => SetProperty(ref _username, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }
        public string VerificationCode { get => _verificationCode; set => SetProperty(ref _verificationCode, value); }

        // El timer actualiza esta propiedad cada segundo y la vista la muestra en formato mm:ss
        public int TimerSeconds { get => _timerSeconds; set { SetProperty(ref _timerSeconds, value); OnPropertyChanged(nameof(TimerDisplay)); OnPropertyChanged(nameof(TimerExpired)); } }
        public string TimerDisplay => TimerExpired ? "EXPIRADO" : $"{_timerSeconds / 60:D2}:{_timerSeconds % 60:D2}";
        public bool TimerExpired => _timerSeconds <= 0;

        // Controlan cuál de los dos pasos está visible en la pantalla
        public bool ShowVerificationStep { get => _showVerificationStep; set { SetProperty(ref _showVerificationStep, value); OnPropertyChanged(nameof(ShowRegistrationStep)); } }
        public bool ShowRegistrationStep => !_showVerificationStep;

        public bool IsLoading { get => _isLoading; set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(IsNotLoading)); } }
        public bool IsNotLoading => !_isLoading;

        // Mensajes de feedback para el usuario
        public string ErrorMessage { get => _errorMessage; set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
        public string SuccessMessage { get => _successMessage; set { SetProperty(ref _successMessage, value); OnPropertyChanged(nameof(HasSuccess)); } }
        public bool HasError => !string.IsNullOrEmpty(_errorMessage);
        public bool HasSuccess => !string.IsNullOrEmpty(_successMessage);

        // Comandos de la vista
        public RelayCommand RequestVerificationCommand { get; }  // envía los datos y solicita el código
        public RelayCommand VerifyCodeCommand { get; }           // verifica el código introducido
        public RelayCommand ResendCodeCommand { get; }           // reenvía el código si caduca
        public RelayCommand NavigateToLoginCommand { get; }      // vuelve manualmente al login

        // Evento para que la vista sepa que tiene que abrir la pantalla de login
        public event Action? NavigateToLogin;

        public RegisterViewModel()
        {
            RequestVerificationCommand = new RelayCommand(async _ => await DoRequestVerificationAsync(), _ => !IsLoading);

            // El botón de verificar solo funciona si no estamos cargando y el código no ha expirado
            VerifyCodeCommand = new RelayCommand(async _ => await DoVerifyAsync(), _ => !IsLoading && !TimerExpired);

            // Reenviar código reutiliza el mismo método que la solicitud inicial
            ResendCodeCommand = new RelayCommand(async _ => await DoRequestVerificationAsync(), _ => !IsLoading);

            NavigateToLoginCommand = new RelayCommand(_ => NavigateToLogin?.Invoke());
        }

        // Paso 1: valida los campos localmente y solicita el código de verificación al servidor
        private async Task DoRequestVerificationAsync()
        {
            // Validaciones básicas antes de llamar al API
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Todos los campos son obligatorios";
                return;
            }
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Las contraseñas no coinciden";
                return;
            }

            IsLoading = true;
            ErrorMessage = "";
            SuccessMessage = "";
            try
            {
                // El servidor envía un email con el código de 6 dígitos al correo indicado
                var (success, data, error) = await ApiClient.PostAsync<AuthResponse>("auth/request-verification",
                    new RegisterRequest { username = Username, email = Email, password = Password });

                if (success)
                {
                    // Pasamos al paso 2 y arrancamos el contador de tiempo
                    ShowVerificationStep = true;
                    SuccessMessage = "Código enviado a tu email";
                    StartTimer();
                }
                else
                {
                    // El servidor puede rechazarlo si el email o nombre de usuario ya existen
                    ErrorMessage = error ?? "Error al solicitar verificación";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error de conexión: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Paso 2: envía el código introducido al servidor para completar el registro
        private async Task DoVerifyAsync()
        {
            // Validación básica: el código siempre tiene 6 dígitos
            if (string.IsNullOrWhiteSpace(VerificationCode) || VerificationCode.Length != 6)
            {
                ErrorMessage = "Introduce un código válido de 6 dígitos";
                return;
            }

            IsLoading = true;
            ErrorMessage = "";
            SuccessMessage = "";
            try
            {
                var (success, data, error) = await ApiClient.PostAsync<AuthResponse>("auth/verify-registration",
                    new VerifyRegistrationRequest { email = Email, code = VerificationCode });

                if (success)
                {
                    // Cuenta creada con éxito: paramos el timer y redirigimos al login
                    _timerCts?.Cancel();
                    SuccessMessage = "¡Cuenta creada con éxito! Redirigiendo...";
                    await Task.Delay(1500); // pequeña pausa para que el usuario lea el mensaje
                    NavigateToLogin?.Invoke();
                }
                else
                {
                    ErrorMessage = error ?? "Código inválido";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error de conexión: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Arranca el contador regresivo de 2 minutos en un hilo en segundo plano.
        // Cada segundo actualiza TimerSeconds en el hilo de UI mediante el Dispatcher.
        private void StartTimer()
        {
            // Si había un timer corriendo (ej. al reenviar el código), lo cancelamos primero
            _timerCts?.Cancel();
            _timerCts = new CancellationTokenSource();
            var token = _timerCts.Token;
            TimerSeconds = 120;

            Task.Run(async () =>
            {
                while (_timerSeconds > 0 && !token.IsCancellationRequested)
                {
                    await Task.Delay(1000, token).ContinueWith(_ => { });
                    if (!token.IsCancellationRequested)
                    {
                        // Actualizamos en el hilo de UI para evitar excepciones de cross-thread
                        App.Current.Dispatcher.Invoke(() => TimerSeconds--);
                    }
                }
            }, token);
        }
    }
}
