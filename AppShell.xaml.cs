using ProyectoFinal_CandelariaPereyra.Views;

namespace ProyectoFinal_CandelariaPereyra
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Rutas fuera del menú
            Routing.RegisterRoute("bookdetail", typeof(BookDetailPage));
            Routing.RegisterRoute("addbook", typeof(AddBookPage));
        }

        private void OnToggleThemeClicked(object? sender, EventArgs e)
        {
            if (Application.Current is null) return;
            var isDark = Application.Current.RequestedTheme == AppTheme.Dark;
            Application.Current.UserAppTheme = isDark ? AppTheme.Light : AppTheme.Dark;
            FlyoutIsPresented = false;
        }
    }
}
