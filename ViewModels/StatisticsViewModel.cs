using System.Windows.Input;
using ProyectoFinal_CandelariaPereyra.Drawables;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Services;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

public class StatisticsViewModel : ViewModelBase
{
    private readonly DatabaseService database;

    public StatisticsDrawable Drawable { get; } = new();

    // Avisa para redibujar
    public event EventHandler? ChartInvalidated;

    public ICommand RefreshCommand { get; }

    public StatisticsViewModel(DatabaseService database)
    {
        this.database = database;
        RefreshCommand = new RelayCommand(async () => await LoadAsync());
    }

    private int totalBooks;
    public int TotalBooks { get => totalBooks; private set => SetProperty(ref totalBooks, value); }

    private int readBooks;
    public int ReadBooks { get => readBooks; private set => SetProperty(ref readBooks, value); }

    private int unreadBooks;
    public int UnreadBooks { get => unreadBooks; private set => SetProperty(ref unreadBooks, value); }

    private int pagesRead;
    public int PagesRead { get => pagesRead; private set => SetProperty(ref pagesRead, value); }

    private double readPercentage;
    public double ReadPercentage { get => readPercentage; private set => SetProperty(ref readPercentage, value); }

    private double chartHeight = StatisticsDrawable.RequiredHeight(1);
    public double ChartHeight { get => chartHeight; private set => SetProperty(ref chartHeight, value); }

    public string Summary => $"{ReadBooks} de {TotalBooks} libros leídos ({ReadPercentage:0}%) · {PagesRead:N0} páginas";

    public async Task LoadAsync()
    {
        try
        {
            IsBusy = true;
            var s = await database.GetStatisticsAsync();
            TotalBooks = s.Total;
            ReadBooks = s.Read;
            UnreadBooks = s.Unread;
            PagesRead = s.PagesRead;
            ReadPercentage = s.ReadPercentage;
            OnPropertyChanged(nameof(Summary));

            Drawable.TotalBooks = s.Total;
            Drawable.ReadBooks = s.Read;
            Drawable.UnreadBooks = s.Unread;
            Drawable.PagesRead = s.PagesRead;
            Drawable.BooksByGenre = s.BooksByGenre;
            ChartHeight = StatisticsDrawable.RequiredHeight(s.BooksByGenre.Count);
            RefreshTheme();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudieron cargar las estadísticas: {ex.Message}");
        }
        finally { IsBusy = false; }
    }

    // Cambia colores y redibuja
    public void RefreshTheme()
    {
        Drawable.IsDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;
        ChartInvalidated?.Invoke(this, EventArgs.Empty);
    }
}
