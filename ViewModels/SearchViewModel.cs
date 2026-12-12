using System.Windows.Input;
using System.Collections.ObjectModel;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Models;
using ProyectoFinal_CandelariaPereyra.Services;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

public class SearchViewModel : ViewModelBase
{
    private readonly BookApiService api;
    private readonly DatabaseService database;
    private string? selectedBookId;

    public ObservableCollection<BookSearchResult> Results { get; } = new();

    public ICommand SearchCommand { get; }
    public ICommand SelectResultCommand { get; }
    public ICommand AddToLibraryCommand { get; }
    public ICommand CloseDetailCommand { get; }

    public SearchViewModel(BookApiService api, DatabaseService database)
    {
        this.api = api;
        this.database = database;
        SearchCommand = new RelayCommand(async () => await SearchAsync());
        SelectResultCommand = new RelayCommand<BookSearchResult>(async r => await ShowDetailAsync(r));
        AddToLibraryCommand = new RelayCommand(async () => await AddToLibraryAsync());
        CloseDetailCommand = new RelayCommand(() => SelectedDetail = null);
    }

    public Task LoadAsync() => Task.CompletedTask;   // no carga nada al abrir

    private string searchText = "";
    public string SearchText { get => searchText; set => SetProperty(ref searchText, value); }

    private string statusMessage = "Busca por título, autor o ISBN.";
    public string StatusMessage
    {
        get => statusMessage;
        private set { if (SetProperty(ref statusMessage, value)) OnPropertyChanged(nameof(HasStatus)); }
    }
    public bool HasStatus => Results.Count == 0 && !IsBusy;
    public int ResultsCount => Results.Count;

    private BookDetail? selectedDetail;
    public BookDetail? SelectedDetail
    {
        get => selectedDetail;
        private set
        {
            if (SetProperty(ref selectedDetail, value))
                OnPropertyChanged(nameof(IsDetailVisible));
        }
    }
    public bool IsDetailVisible => SelectedDetail is not null;

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await DialogHelper.ShowErrorAsync("Escribe un título, autor o ISBN para buscar.");
            return;
        }
        try
        {
            IsBusy = true;
            Results.Clear();
            var found = await api.SearchBooksAsync(SearchText);
            foreach (var r in found) Results.Add(r);
            StatusMessage = found.Count == 0 ? $"Sin resultados para \"{SearchText}\"." : "";
        }
        catch (TaskCanceledException)
        {
            StatusMessage = "La búsqueda tardó demasiado. Revisa tu conexión.";
            await DialogHelper.ShowErrorAsync(StatusMessage);
        }
        catch (ApiLimitException ex)
        {
            StatusMessage = "Se alcanzó el límite de consultas de Google Books.";
            await DialogHelper.ShowErrorAsync(ex.Message);
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = "No se pudo conectar con Google Books.";
            await DialogHelper.ShowErrorAsync($"{ex.Message}\nRevisa tu conexión a Internet.");
        }
        catch (Exception ex)
        {
            StatusMessage = "Ocurrió un error durante la búsqueda.";
            await DialogHelper.ShowErrorAsync(ex.Message);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(HasStatus));
            OnPropertyChanged(nameof(ResultsCount));
        }
    }

    private async Task ShowDetailAsync(BookSearchResult? result)
    {
        if (result is null) return;
        try
        {
            IsBusy = true;
            selectedBookId = result.Id;
            var detail = await api.GetBookDetailAsync(result.Id);
            if (string.IsNullOrEmpty(detail.CoverUrl)) detail.CoverUrl = result.ThumbnailUrl;
            SelectedDetail = detail;
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudieron cargar los detalles: {ex.Message}");
        }
        finally { IsBusy = false; OnPropertyChanged(nameof(HasStatus)); }
    }

    private async Task AddToLibraryAsync()
    {
        var d = SelectedDetail;
        if (d is null) return;
        try
        {
            IsBusy = true;
            var isbn = d.ISBN;
            if (!string.IsNullOrEmpty(isbn) && await database.GetBookByIsbnAsync(isbn) is not null)
            {
                await DialogHelper.ShowErrorAsync("Este libro ya está en tu biblioteca.");
                return;
            }

            var book = new Book
            {
                Title = Truncate(d.Title, 200),
                Author = Truncate(d.Author, 100),
                ISBN = Truncate(isbn, 20),
                Year = d.PublishedYear,
                Pages = d.PageCount,
                Genre = Truncate(BookCatalog.MapGenre(d.Categories), 50),
                CoverUrl = Truncate(d.CoverUrl, 500),
                Notes = "",
                IsRead = false,
                Rating = 0,
                DateAdded = DateTime.Now
            };
            await database.SaveBookAsync(book);
            SelectedDetail = null;
            await DialogHelper.ShowSuccessAsync($"\"{book.Title}\" se agregó a tu biblioteca.");
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo agregar el libro: {ex.Message}");
        }
        finally { IsBusy = false; }
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max];
}
