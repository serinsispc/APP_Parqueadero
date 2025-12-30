using Microsoft.Extensions.Logging;
using ZXing.Net.Maui;            // lector ZXing
using ZXing.Net.Maui.Controls;
using CommunityToolkit.Maui;     // 👈 AGREGADO (Toolkit)
using CommunityToolkit.Maui.Views;

namespace AppParqueadero
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseBarcodeReader()       // ZXing
                .UseMauiCommunityToolkit()  // 👈 ACTIVAR EL TOOLKIT
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
