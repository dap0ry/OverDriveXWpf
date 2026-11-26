namespace OverDriveXWpf.Core
{
    // SessionManager guarda los datos de la sesión activa del usuario mientras la app está abierta.
    // Funciona como un "carnet de identidad" global: una vez que el usuario hace login,
    // cualquier parte de la app puede consultar su token, ID o nombre de aquí.
    public static class SessionManager
    {
        // Token JWT que enviamos en cada petición para autenticarnos con el servidor
        public static string? Token { get; private set; }

        // ID único del usuario en la base de datos
        public static string? UserId { get; private set; }

        // Nombre de usuario para mostrarlo en la interfaz
        public static string? Username { get; private set; }

        // URL del avatar (imagen de perfil), se carga desde la API
        public static string? AvatarUrl { get; set; }

        // Personaje completo activo del usuario (se usa en el dashboard)
        public static string? UserFullChar { get; set; }

        // Se llama justo después de un login exitoso para guardar todos los datos del usuario
        public static void SaveSession(string token, string userId, string username)
        {
            Token = token;
            UserId = userId;
            Username = username;

            // Le pasamos el token a ApiClient para que lo incluya en todas las peticiones futuras
            ApiClient.SetToken(token);
        }

        // Se llama al cerrar sesión: borra todos los datos y limpia el token del cliente HTTP
        public static void ClearSession()
        {
            Token = null;
            UserId = null;
            Username = null;
            AvatarUrl = null;
            UserFullChar = null;

            // Quitamos el token de la cabecera, así las siguientes peticiones van sin autenticar
            ApiClient.SetToken(null);
        }

        // Propiedad de conveniencia para saber si hay una sesión activa
        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);
    }
}
