using Microsoft.Maui.Controls;

namespace AppParqueadero
{
    public partial class RegistroVehiculosPage : ContentPage
    {
        public RegistroVehiculosPage()
        {
            InitializeComponent();

            // Inicializamos fechas de ejemplo
            var ahora = DateTime.Now;

        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            PlacaGrandeEntry.Focus();


        }
        private void OnVetarClicked(object sender, EventArgs e)
        {
            // TODO: lógica para vetar la placa
        }
        private void PlacaGrandeEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(PlacaGrandeEntry.Text)) return;

            int cursor = PlacaGrandeEntry.CursorPosition;

            // Convertir a mayúscula
            PlacaGrandeEntry.TextChanged -= PlacaGrandeEntry_TextChanged; // evitar bucle
            PlacaGrandeEntry.Text = PlacaGrandeEntry.Text.ToUpper();
            PlacaGrandeEntry.TextChanged += PlacaGrandeEntry_TextChanged;

            PlacaGrandeEntry.CursorPosition = cursor; // mantener cursor
        }

        private void OnMotoClicked(object sender, EventArgs e) { /* seleccionar tipo */ }

        private void OnAutoClicked(object sender, EventArgs e) { /* seleccionar tipo */ }

        private void OnCamionetaClicked(object sender, EventArgs e) { /* seleccionar tipo */ }

        private void OnCamionClicked(object sender, EventArgs e) { /* seleccionar tipo */ }

        private void OnRegistrarClicked(object sender, EventArgs e)
        {
            // Aquí luego:
            // 1. Armar modelo
            // 2. Llamar a tu API REST con ClassAPI
            // 3. Mostrar ticket / pasar a pantalla de cobro
        }

        private async void btnBuscar_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PlacaGrandeEntry.Text))
            {
                // Abrir escáner cuando la placa está vacía
                await Navigation.PushAsync(new ScannerPage(codigo =>
                {
                    // Aquí recibes el código leído por cámara
                    PlacaGrandeEntry.Text = codigo.ToUpper(); // lo dejamos en MAYÚSCULAS
                }));
            }
            else
            {
                // Lógica cuando ya hay placa escrita
                await BuscarPorPlacaAsync(PlacaGrandeEntry.Text);
            }
        }

        // Ejemplo de gancho:
        private async Task BuscarPorPlacaAsync(string placa)
        {
            // TODO: llamar tu API o lógica de búsqueda
            await DisplayAlert("Buscar", $"Buscando vehículo con placa: {placa}", "OK");
        }

    }
}
