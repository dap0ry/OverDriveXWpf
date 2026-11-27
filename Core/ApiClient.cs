using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OverDriveXWpf.Core
{
    // ApiClient es la clase central que se encarga de hablar con el servidor de OverDriveX.
    // Toda la comunicación HTTP pasa por aquí: GET para obtener datos, POST para enviarlos.
    // Usamos una instancia compartida de HttpClient para no abrir una conexión nueva cada vez.
    public static class ApiClient
    {
        // Una sola instancia de HttpClient para toda la app (buena práctica en .NET)
        private static readonly HttpClient _client;

        // URL base del servidor de la API en producción
        private const string BASE_URL = "https://overdrivexapi.onrender.com/";

        // Constructor estático: se ejecuta la primera vez que se usa esta clase
        static ApiClient()
        {
            _client = new HttpClient { BaseAddress = new Uri(BASE_URL) };

            // Le decimos al servidor que esperamos JSON como respuesta
            _client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Establece o limpia el token de autenticación Bearer.
        // Se llama tras el login para que todas las peticiones posteriores vayan autenticadas.
        public static void SetToken(string? token)
        {
            _client.DefaultRequestHeaders.Authorization =
                string.IsNullOrEmpty(token)
                    ? null
                    : new AuthenticationHeaderValue("Bearer", token);
        }

        // Realiza una petición GET al endpoint indicado y deserializa la respuesta en el tipo T.
        // Lanza excepción si el servidor devuelve un error HTTP.
        public static async Task<T?> GetAsync<T>(string endpoint)
        {
            var response = await _client.GetAsync(endpoint);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Intentamos sacar el mensaje de error del JSON de respuesta
                string errorMessage = $"HTTP {response.StatusCode}";
                try
                {
                    var err = JsonConvert.DeserializeObject<dynamic>(json);
                    errorMessage = err?.msg ?? err?.error ?? errorMessage;
                }
                catch { }
                throw new Exception(errorMessage);
            }

            return JsonConvert.DeserializeObject<T>(json);
        }

        // Realiza una petición POST enviando el objeto `body` como JSON.
        // Devuelve una tupla: (éxito, datos deserializados, mensaje de error).
        // Así el ViewModel puede saber si la operación fue bien sin lanzar excepciones.
        public static async Task<(bool Success, T? Data, string? Error)> PostAsync<T>(string endpoint, object body)
        {
            // Serializamos el objeto a JSON para enviarlo en el cuerpo
            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(endpoint, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                // Todo bien, devolvemos los datos
                return (true, JsonConvert.DeserializeObject<T>(responseJson), null);
            }

            // Si el servidor devolvió un error, intentamos extraer el mensaje del JSON
            try
            {
                var err = JsonConvert.DeserializeObject<dynamic>(responseJson);
                string? msg = err?.msg ?? err?.error ?? "Error desconocido";
                return (false, default, msg);
            }
            catch
            {
                // Si ni siquiera podemos parsear el error, devolvemos un mensaje genérico
                return (false, default, "Error de conexión");
            }
        }
    }
}
