using Microsoft.Extensions.Logging;
using ProyectoFinal_CandelariaPereyra.Services;
using ProyectoFinal_CandelariaPereyra.ViewModels;
using ProyectoFinal_CandelariaPereyra.Views;

namespace ProyectoFinal_CandelariaPereyra
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Servicios
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<BookApiService>();

            // ViewModels
            builder.Services.AddTransient<LibraryViewModel>();
            builder.Services.AddTransient<BookDetailViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
            builder.Services.AddTransient<StatisticsViewModel>();
            builder.Services.AddTransient<AddBookViewModel>();

            // Páginas
            builder.Services.AddTransient<LibraryPage>();
            builder.Services.AddTransient<BookDetailPage>();
            builder.Services.AddTransient<SearchPage>();
            builder.Services.AddTransient<StatisticsPage>();
            builder.Services.AddTransient<AddBookPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
