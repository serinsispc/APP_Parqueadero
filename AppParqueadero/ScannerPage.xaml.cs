using System;
using System.Linq;
using Microsoft.Maui.Controls;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace AppParqueadero
{
    public partial class ScannerPage : ContentPage
    {
        private readonly Action<string> _onCodeDetected;
        private CameraBarcodeReaderView _cameraView;

        public ScannerPage(Action<string> onCodeDetected)
        {
            InitializeComponent();
            _onCodeDetected = onCodeDetected;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (_cameraView == null)
            {
                _cameraView = new CameraBarcodeReaderView
                {
                    HorizontalOptions = LayoutOptions.FillAndExpand,
                    VerticalOptions = LayoutOptions.FillAndExpand,
                    IsDetecting = true,
                    AutomationId = "BarcodeCamera"
                };

                _cameraView.Options = new BarcodeReaderOptions
                {
                    Formats = BarcodeFormats.All,
                    AutoRotate = true,
                    Multiple = false
                };

                _cameraView.BarcodesDetected += CameraView_BarcodesDetected;

                // Insertamos la cámara al fondo del Grid
                RootGrid.Children.Insert(0, _cameraView);
            }
            else
            {
                _cameraView.IsDetecting = true;
            }
        }

        protected override void OnDisappearing()
        {
            if (_cameraView != null)
                _cameraView.IsDetecting = false;

            base.OnDisappearing();
        }

        private void CameraView_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            var result = e.Results?.FirstOrDefault();
            if (result == null)
                return;

            Dispatcher.Dispatch(async () =>
            {
                _cameraView.IsDetecting = false;

                // Devolvemos el código leído a la página anterior
                _onCodeDetected?.Invoke(result.Value);

                await Navigation.PopAsync();
            });
        }
    }
}
