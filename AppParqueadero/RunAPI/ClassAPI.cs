using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace RunApi
{
    public class ClassAPI
    {
        public static string ErrorProsesoDian { get; private set; }

        private readonly HttpClient _httpClient;

        // ENDPOINTS (ajusta si los cambias)
        public string UrlEndPoint { get; set; } = "https://www.serinsispc.com/ApiParqueadero";
        //public string UrlEndPoint { get; set; } = "https://localhost:7287";
        //public string UrlEndPoint { get; set; } = "http://localhost/api";
        public string UrlEndPintDIAN { get; set; } = "https://erog.apifacturacionelectronica.xyz";

        // Token por defecto de tu API
        public string token_ { get; set; } = "4007005B-3F7A-4D5B-A6E3-0711DF09FA55";

        public ClassAPI(HttpClient httpClient = null)
        {
            // Compartir HttpClient es buena práctica en .NET 8
            _httpClient = httpClient ?? new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        /// <summary>
        /// Método equivalente al que tenías en .NET 4, pero usando HttpClient (.NET 8).
        /// </summary>
        /// <param name="url">Ruta del endpoint (ej: "/Parqueadero/IngresarVehiculo").</param>
        /// <param name="nombreDB">Nombre de la base de datos (se va en el header X-NombreDB).</param>
        /// <param name="json">JSON a enviar en el body.</param>
        /// <param name="dian">true = usar UrlEndPintDIAN, false = usar UrlEndPoint.</param>
        /// <param name="token">Token Bearer. Si es null y dian=false, usa token_.</param>
        public async Task<string> HttpWebRequestPostAsync(
            string url,
            string nombreDB = null,
            string json = null,
            bool dian = false,
            string token = null)
        {
            ErrorProsesoDian = null;

            // Base URL según si es DIAN o tu API
            string baseUrl = dian ? UrlEndPintDIAN : UrlEndPoint;

            // Si no es DIAN y no enviaron token, usamos el token por defecto
            if (!dian && string.IsNullOrWhiteSpace(token))
                token = token_;

            // Construimos la URL completa
            var uriBase = new Uri(baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/");
            var uri = new Uri(uriBase, url.TrimStart('/'));

            using var request = new HttpRequestMessage(HttpMethod.Post, uri);

            // Headers
            request.Headers.Accept.Clear();
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            if (!string.IsNullOrWhiteSpace(nombreDB))
                request.Headers.Add("X-NombreDB", nombreDB);

            // Contenido (aunque sea vacío)
            var payload = json ?? string.Empty;
            request.Content = new StringContent(payload, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead
                ).ConfigureAwait(false);

                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    // Guardamos error DIAN para revisar luego
                    if (dian)
                        ErrorProsesoDian = content;

                    // Igual que antes: devolvemos código + texto
                    return $"HTTP {(int)response.StatusCode} - {response.ReasonPhrase}\n{content}";
                }

                return content;
            }
            catch (HttpRequestException ex)
            {
                ErrorProsesoDian = ex.Message;
                return ex.Message;
            }
            catch (TaskCanceledException ex)
            {
                // Normalmente significa timeout
                ErrorProsesoDian = ex.Message;
                return "La solicitud excedió el tiempo de espera: " + ex.Message;
            }
            catch (Exception ex)
            {
                ErrorProsesoDian = ex.Message;
                return ex.Message;
            }
        }
    }
}
