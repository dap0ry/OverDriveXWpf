using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using OverDriveXWpf.Core;
using OverDriveXWpf.Models;

namespace OverDriveXWpf.ViewModels
{
    // LoginViewModel se encarga de toda la lógica del formulario de inicio de sesión.
    // Gestiona: validación de campos, llamada al API, bloqueo por intentos fallidos,
    // persistencia del bloqueo entre reinicios y el panel de credenciales de prueba.
    public class LoginViewModel : BaseViewModel
    {
        // ── Bloqueo persistente entre reinicios ───────────────────────────────────
        // Guardamos la fecha de expiración del bloqueo en un archivo local.
        // Así si el usuario cierra la app durante el bloqueo, al reabrir sigue bloqueado.
        private static readonly string LockoutFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OverDriveXWpf", "lockout.dat");

        // Número de intentos fallidos antes de bloquear el botón de login
        private const int MaxAttempts = 3;

        // Duración del bloqueo en segundos (2 minutos)
        private const int LockoutSeconds = 120;

        private int _failedAttempts;
        private DateTime _lockoutUntil = DateTime.MinValue;

        // Timer que corre en el hilo de UI para actualizar la cuenta atrás cada segundo
        private readonly DispatcherTimer _countdownTimer;

        // ── Estado de la UI ──────────────────────────────────────────────────────
        private string _email = "";
        private string _password = "";
        private string _errorMessage = "";
        private bool _isLoading;
        private string _lockoutMessage = "";
        private bool _devModeVisible;

        // Propiedades enlazadas a los controles de la vista
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
        public bool IsLoading { get => _isLoading; set { SetProperty(ref _isLoading, value); OnPropertyChanged(nameof(IsNotLoading)); } }
        public bool IsNotLoading => !_isLoading;

        // Se calcula en tiempo real: el botón se desactiva si la fecha actual es antes de la expiración
        public bool IsLockedOut => DateTime.Now < _lockoutUntil;

        // Mensaje que se muestra en el banner rojo de bloqueo ("Cuenta bloqueada — espera 1:45")
        public string LockoutMessage { get => _lockoutMessage; set => SetProperty(ref _lockoutMessage, value); }

        // Controla si se muestra el panel de credenciales de prueba para el corrector
        public bool DevModeVisible { get => _devModeVisible; set => SetProperty(ref _devModeVisible, value); }

        // Comandos disponibles en la vista
        public RelayCommand LoginCommand { get; }
        public RelayCommand NavigateToRegisterCommand { get; }
        public RelayCommand ToggleDevModeCommand { get; }

        // Eventos que escucha la LoginView para saber qué hacer después
        public event Action? LoginSuccess;
        public event Action? NavigateToRegister;

        public LoginViewModel()
        {
            // El comando de login solo se puede ejecutar si: no está cargando, hay email y
            // contraseña escritos, y la cuenta no está bloqueada
            LoginCommand = new RelayCommand(
                async _ => await DoLoginAsync(),
                _ => !IsLoading && !string.IsNullOrWhiteSpace(Email)
                                && !string.IsNullOrWhiteSpace(Password)
                                && !IsLockedOut);

            NavigateToRegisterCommand = new RelayCommand(_ => NavigateToRegister?.Invoke());

            // Al hacer click en "Modo Desarrollador" se muestra u oculta el panel de credenciales
            ToggleDevModeCommand = new RelayCommand(_ => DevModeVisible = !DevModeVisible);

            // Timer de cuenta atrás: se actualiza cada segundo mientras la app está abierta
            _countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _countdownTimer.Tick += OnCountdownTick;

            // Al iniciar, comprobamos si había un bloqueo guardado del anterior arranque
            LoadLockoutFromFile();
            if (IsLockedOut)
                _countdownTimer.Start();
        }

        // ── Cuenta atrás del bloqueo ──────────────────────────────────────────────
        private void OnCountdownTick(object? sender, EventArgs e)
        {
            var remaining = _lockoutUntil - DateTime.Now;

            if (remaining <= TimeSpan.Zero)
            {
                // El bloqueo ha expirado: limpiamos mensajes y rehabilitamos el botón
                _countdownTimer.Stop();
                LockoutMessage = "";
                ErrorMessage = "";
                OnPropertyChanged(nameof(IsLockedOut));
                CommandManager.InvalidateRequerySuggested(); // forzamos re-evaluación del CanExecute
            }
            else
            {
                // Actualizamos el mensaje con el tiempo restante en formato m:ss
                int mins = (int)remaining.TotalMinutes;
                int secs = remaining.Seconds;
                LockoutMessage = $"Cuenta bloqueada — espera {mins}:{secs:D2}";
                OnPropertyChanged(nameof(IsLockedOut));
            }
        }

        // ── Gestión del bloqueo ───────────────────────────────────────────────────
        private void ApplyLockout()
        {
            // Calculamos cuándo expira y lo guardamos en disco para persistir entre reinicios
            _lockoutUntil = DateTime.Now.AddSeconds(LockoutSeconds);
            SaveLockoutToFile();
            _failedAttempts = 0;
            OnPropertyChanged(nameof(IsLockedOut));
            _countdownTimer.Start();
        }

        private void SaveLockoutToFile()
        {
            try
            {
                // Creamos la carpeta si no existe y guardamos la fecha en formato ISO 8601
                Directory.CreateDirectory(Path.GetDirectoryName(LockoutFile)!);
                File.WriteAllText(LockoutFile, _lockoutUntil.ToString("o"));
            }
            catch { /* si no se puede escribir el archivo, simplemente ignoramos el error */ }
        }

        private void LoadLockoutFromFile()
        {
            try
            {
                if (!File.Exists(LockoutFile)) return;

                var text = File.ReadAllText(LockoutFile);

                // Solo aplicamos el bloqueo si la fecha leída es en el futuro
                if (DateTime.TryParse(text, null,
                        System.Globalization.DateTimeStyles.RoundtripKind,
                        out var until) && until > DateTime.Now)
                {
                    _lockoutUntil = until;
                }
            }
            catch { /* si el archivo está corrupto o no se puede leer, lo ignoramos */ }
        }

        // ── Lógica del login ─────────────────────────────────────────────────────
        private async Task DoLoginAsync()
        {
            IsLoading = true;
            ErrorMessage = "";

            try
            {
                // Enviamos el email y la contraseña en texto plano (el servidor la hashea en su lado)
                var (success, data, error) = await ApiClient.PostAsync<AuthResponse>("login", new LoginRequest
                {
                    email = Email,
                    password = Password
                });

                if (success && data?.access_token != null)
                {
                    // Login correcto: reseteamos intentos y borramos el archivo de bloqueo
                    _failedAttempts = 0;
                    try { if (File.Exists(LockoutFile)) File.Delete(LockoutFile); } catch { }

                    // Extraemos el userID del payload del JWT (o usamos el del servidor como fallback)
                    var token = data.access_token;
                    var userId = ExtractUserIdFromToken(token) ?? data.user_id ?? Email;
                    var username = data.username ?? Email;

                    // Guardamos la sesión y notificamos a la vista para que abra el MainWindow
                    SessionManager.SaveSession(token, userId, username);
                    LoginSuccess?.Invoke();
                }
                else
                {
                    // Login fallido: incrementamos el contador de intentos
                    _failedAttempts++;
                    int remaining = MaxAttempts - _failedAttempts;

                    if (_failedAttempts >= MaxAttempts)
                    {
                        // Demasiados intentos — aplicamos el bloqueo de 2 minutos
                        ErrorMessage = "Demasiados intentos fallidos. Acceso bloqueado 2 minutos.";
                        ApplyLockout();
                    }
                    else
                    {
                        // Aún quedan intentos — mostramos cuántos le quedan al usuario
                        ErrorMessage = error != null
                            ? $"{error} ({remaining} intento{(remaining == 1 ? "" : "s")} restante{(remaining == 1 ? "" : "s")})"
                            : $"Credenciales incorrectas ({remaining} intento{(remaining == 1 ? "" : "s")} restante{(remaining == 1 ? "" : "s")})";
                    }
                }
            }
            catch (Exception ex)
            {
                // Error de red o del servidor: mostramos el mensaje técnico
                ErrorMessage = "Error de conexión: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Extrae el "sub" (subject = ID de usuario) del payload del token JWT.
        // El JWT tiene 3 partes separadas por puntos; la segunda es el payload en Base64.
        private string? ExtractUserIdFromToken(string token)
        {
            try
            {
                var parts = token.Split('.');
                if (parts.Length > 1)
                {
                    // Base64 URL-safe → Base64 estándar (reemplazando - y _ por + y /)
                    var payload = parts[1];
                    payload = payload.Replace('-', '+').Replace('_', '/');

                    // Añadimos padding si falta (Base64 requiere múltiplos de 4)
                    switch (payload.Length % 4)
                    {
                        case 2: payload += "=="; break;
                        case 3: payload += "="; break;
                    }

                    var jsonBytes = Convert.FromBase64String(payload);
                    var json = System.Text.Encoding.UTF8.GetString(jsonBytes);
                    var jwtData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
                    return jwtData?.sub?.ToString();
                }
            }
            catch { }
            return null;
        }
    }
}
