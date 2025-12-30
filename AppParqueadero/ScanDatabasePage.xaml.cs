using RunApi;
using ZXing.Net.Maui;

namespace AppParqueadero
{
    public partial class ScanDatabasePage : ContentPage
    {
        private bool _procesado = false;

        public ScanDatabasePage()
        {
            InitializeComponent();
        }

        private void CameraView_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            if (_procesado)
                return;

            var qr = e.Results?.FirstOrDefault()?.Value;

            if (string.IsNullOrWhiteSpace(qr))
                return;

            _procesado = true;

            // Todo lo que toca UI y navegación se hace en el hilo principal
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                cameraView.IsDetecting = false;

                // Guardar el valor leído como base de datos
                AppSettings.NombreDB = qr.Trim();
                ResultLabel.Text = $"Base de datos: {qr}";

                await DisplayAlert("QR leído",
                    $"Base de datos: {qr}",
                    "Continuar");

                // Navegar al login
                await Navigation.PushAsync(new MainPage());
            });
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (status == PermissionStatus.Granted)
            {
                cameraView.IsDetecting = true;
            }
            else
            {
                // No hay cámara, pero el usuario puede usar la opción manual
                await DisplayAlert("Permiso requerido",
                    "La aplicación necesita acceso a la cámara para escanear el código QR. " +
                    "También puedes escribir el nombre de la base de datos manualmente.",
                    "OK");
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            cameraView.IsDetecting = false;
        }

        // 🔹 NUEVO: botón para usar el nombre de base de datos manualmente
        private async void BtnConfirmarManual_Clicked(object sender, EventArgs e)
        {
            var nombreDb = ManualDbEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(nombreDb))
            {
                await DisplayAlert("Dato requerido",
                    "Por favor escribe el nombre de la base de datos.",
                    "OK");
                return;
            }

            // Marcamos como procesado para que ya no use el QR
            _procesado = true;
            cameraView.IsDetecting = false;

            // Guardar la base de datos manual
            AppSettings.NombreDB = nombreDb;
            ResultLabel.Text = $"Base de datos: {nombreDb}";

            await DisplayAlert("Configuración guardada",
                $"Se usará la base de datos:\n{nombreDb}",
                "Continuar");

            // Ir al login
            await Navigation.PushAsync(new MainPage());
        }
    }
}
