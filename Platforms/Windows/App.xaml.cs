using Microsoft.UI.Xaml;

// Proyecto WinUI

namespace ProyectoFinal_CandelariaPereyra.WinUI
{
    // App de Windows
    public partial class App : MauiWinUIApplication
    {
        // Inicia la app
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
