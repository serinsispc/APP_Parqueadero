using CommunityToolkit.Maui.Views;
using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace AppParqueadero;

public partial class PopupAlert : Popup
{
    public PopupAlert(string titulo, string mensaje, string tipo = "warning")
    {
        InitializeComponent();

        LblTitulo.Text = titulo;
        LblMensaje.Text = mensaje;

        // Cambiar el icono según el tipo
        switch (tipo.ToLower())
        {
            case "success":
                Icono.Text = "✅";
                break;

            case "error":
                Icono.Text = "❌";
                break;

            case "info":
                Icono.Text = "ℹ️";
                break;

            case "warning":
            default:
                Icono.Text = "⚠️";
                break;
        }
    }

    // Animación de ENTRADA
    private async void RootLayout_Loaded(object sender, EventArgs e)
    {
        // Aparece con fade + zoom + deslizamiento hacia arriba
        await Task.WhenAll(
            RootLayout.FadeTo(1, 200, Easing.CubicOut),
            RootLayout.ScaleTo(1, 200, Easing.CubicOut),
            RootLayout.TranslateTo(0, 0, 200, Easing.CubicOut)
        );
    }

    // Animación de SALIDA
    private async void CerrarPopup(object sender, EventArgs e)
    {
        await Task.WhenAll(
            RootLayout.FadeTo(0, 150, Easing.CubicIn),
            RootLayout.ScaleTo(0.8, 150, Easing.CubicIn),
            RootLayout.TranslateTo(0, 20, 150, Easing.CubicIn)
        );

        Close();
    }
}
