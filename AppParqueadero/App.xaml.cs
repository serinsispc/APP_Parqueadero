namespace AppParqueadero
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Arrancamos en la página del lector de QR, dentro de NavigationPage
            MainPage = new NavigationPage(new ScanDatabasePage());
        }
    }
}
