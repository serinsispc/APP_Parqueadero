using CommunityToolkit.Maui.Views;
using Newtonsoft.Json;
using RunApi;
using RunApi.Models.Views;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace AppParqueadero
{
    public partial class MainPage : ContentPage
    {
        private bool _isBusy = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (_isBusy)
                return;

            _isBusy = true;

            try
            {
                var usuario = UsuarioEntry.Text?.Trim();
                var clave = PasswordEntry.Text;

                if (string.IsNullOrWhiteSpace(usuario) ||
                    string.IsNullOrWhiteSpace(clave))
                {
                    await this.ShowPopupAsync(new PopupAlert(
                        "Datos incompletos",
                        "Por favor ingresa usuario y contraseña.",
                        "warning"
                    ));
                    return;
                }

                BtnLogin.IsEnabled = false;
                BtnLogin.Text = "Ingresando...";

                var api = new ClassAPI();
                var url = "/api/V_Usuario/ConsultarLogin";
                var obj = new { user = usuario, password = clave };
                string json = JsonConvert.SerializeObject(obj);

                string resp;

                // 1) Llamar a la API con try/catch propio
                try
                {
                    resp = await api.HttpWebRequestPostAsync(url, AppSettings.NombreDB, json);
                }
                catch (Exception exApi)
                {
                    Debug.WriteLine($"Error llamando API: {exApi}");
                    await this.ShowPopupAsync(new PopupAlert(
                        "Error de conexión",
                        "No se pudo conectar con el servidor. Verifique Internet o la configuración del servidor.",
                        "error"
                    ));
                    return;
                }

                if (string.IsNullOrWhiteSpace(resp))
                {
                    await this.ShowPopupAsync(new PopupAlert(
                        "Respuesta vacía",
                        "El servidor no devolvió datos. Contacte al administrador.",
                        "error"
                    ));
                    return;
                }

                // 2) Deserializar con protección
                V_Usuario respapi;
                try
                {
                    respapi = JsonConvert.DeserializeObject<V_Usuario>(resp);
                }
                catch (Exception exJson)
                {
                    Debug.WriteLine($"Error deserializando respuesta: {exJson}\nRESP: {resp}");
                    await this.ShowPopupAsync(new PopupAlert(
                        "Error en los datos",
                        "El servidor devolvió un formato inesperado. Contacte al administrador.",
                        "error"
                    ));
                    return;
                }

                if (respapi == null || respapi.id_Usuario == 0)
                {
                    await this.ShowPopupAsync(new PopupAlert(
                        "Acceso denegado",
                        "Usuario o contraseña incorrectos.",
                        "error"
                    ));
                    return;
                }

                // Login OK
                await this.ShowPopupAsync(new PopupAlert(
                    $"Bienvenido {respapi.nombreTipoUsuario}",
                    "Usuario correcto.",
                    "success"
                ));

                // Navegar al parqueo
                await Navigation.PushAsync(new RegistroVehiculosPage());
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error general en OnLoginClicked: {ex}");
                await this.ShowPopupAsync(new PopupAlert(
                    "Error inesperado",
                    ex.Message,
                    "error"
                ));
            }
            finally
            {
                _isBusy = false;
                BtnLogin.IsEnabled = true;
                BtnLogin.Text = "Ingresar";
            }
        }

        // Botón de "Configurar servidor" (por ahora solo muestra un mensaje).
        // Luego aquí podemos abrir otra página para guardar la URL de tu API, nombre de BD, etc.
        private async void OnConfigClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Configuración",
                "Aquí más adelante abriremos la pantalla para configurar la URL del servidor, base de datos, etc.",
                "Aceptar");
        }
    }
}
