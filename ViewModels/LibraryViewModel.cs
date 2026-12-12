using System.Windows.Input;
using System.Collections.ObjectModel;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Models;
using ProyectoFinal_CandelariaPereyra.Services;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

public class LibraryViewModel : ViewModelBase
{
    public const string FilterAll = "All";
    public const string FilterRead = "Read";
    public const string FilterUnread = "Unread";
    public const string FilterGenre = "Genre";

    private readonly DatabaseService database;
    private List<Book> sourceBooks = new();       // libros filtrados

    public ObservableCollection<Book> Books { get; } = new();
    public ObservableCollection<string> Genres { get; } = new();

    // Vuelve al inicio de la lista
    public event EventHandler? BooksReloaded;

    public ICommand AddBookCommand { get; }
    public ICommand ViewDetailsCommand { get; }
    public ICommand MarkAsReadCommand { get; }
    public ICommand DeleteBookCommand { get; }
    public ICommand FilterCommand { get; }
    public ICommand FilterByGenreCommand { get; }
    public ICommand RefreshCommand { get; }

    public LibraryViewModel(DatabaseService database)
    {
        this.database = database;
        AddBookCommand = new RelayCommand(async () => await AddBookAsync());
        ViewDetailsCommand = new RelayCommand<Book>(async b => await ViewDetailsAsync(b));
        MarkAsReadCommand = new RelayCommand<Book>(async b => await ToggleReadAsync(b));
        DeleteBookCommand = new RelayCommand<Book>(async b => await DeleteBookAsync(b));
        FilterCommand = new RelayCommand<string>(async f => await ApplyFilterAsync(f ?? FilterAll));
        FilterByGenreCommand = new RelayCommand<string>(async g => await FilterByGenreAsync(g));
        RefreshCommand = new RelayCommand(async () => await LoadAsync());
    }

    // Propiedades
    private string searchText = string.Empty;
    public string SearchText
    {
        get => searchText;
        set
        {
            if (SetProperty(ref searchText, value ?? string.Empty))
                ApplySearch();                       // búsqueda
        }
    }

    private string selectedFilter = FilterAll;
    public string SelectedFilter
    {
        get => selectedFilter;
        private set
        {
            if (SetProperty(ref selectedFilter, value))
            {
                OnPropertyChanged(nameof(IsAllSelected));
                OnPropertyChanged(nameof(IsReadSelected));
                OnPropertyChanged(nameof(IsUnreadSelected));
                OnPropertyChanged(nameof(IsGenreSelected));
            }
        }
    }

    public bool IsAllSelected => SelectedFilter == FilterAll;
    public bool IsReadSelected => SelectedFilter == FilterRead;
    public bool IsUnreadSelected => SelectedFilter == FilterUnread;
    public bool IsGenreSelected => SelectedFilter == FilterGenre;

    private string? selectedGenre;
    public string? SelectedGenre
    {
        get => selectedGenre;
        set
        {
            if (selectedGenre == value) return;
            selectedGenre = value;
            OnPropertyChanged();
            if (!string.IsNullOrEmpty(value))
                FilterByGenreCommand.Execute(value);
        }
    }

    // Contadores
    private int libraryTotal;
    public int LibraryTotal { get => libraryTotal; private set => SetProperty(ref libraryTotal, value); }

    private int libraryRead;
    public int LibraryRead { get => libraryRead; private set => SetProperty(ref libraryRead, value); }

    public int TotalBooks => LibraryTotal;
    public int ReadBooks => LibraryRead;
    public int BooksCount => Books.Count;                       // libros visibles
    public double ReadPercentage => LibraryTotal == 0 ? 0 : Math.Round(LibraryRead * 100.0 / LibraryTotal, 0);
    public string SummaryText => $"{LibraryTotal} libros · {LibraryRead} leídos ({ReadPercentage:0}%)";
    public bool IsLibraryEmpty => LibraryTotal == 0;
    public bool HasGenres => Genres.Count > 0;
    public string EmptyTitle => IsLibraryEmpty ? "Tu biblioteca está vacía" : "Sin resultados";
    public string EmptyMessage => IsLibraryEmpty
        ? "Agrega tu primer libro o búscalo en Google Books."
        : "Ningún libro coincide con el filtro o la búsqueda.";

    private void RaiseCounters()
    {
        OnPropertyChanged(nameof(TotalBooks));
        OnPropertyChanged(nameof(ReadBooks));
        OnPropertyChanged(nameof(BooksCount));
        OnPropertyChanged(nameof(ReadPercentage));
        OnPropertyChanged(nameof(SummaryText));
        OnPropertyChanged(nameof(IsLibraryEmpty));
        OnPropertyChanged(nameof(HasGenres));
        OnPropertyChanged(nameof(EmptyTitle));
        OnPropertyChanged(nameof(EmptyMessage));
    }

    // Carga
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var stats = await database.GetStatisticsAsync();
            LibraryTotal = stats.Total;
            LibraryRead = stats.Read;

            var genres = await database.GetGenresAsync();
            Genres.Clear();
            foreach (var g in genres) Genres.Add(g);

            if (SelectedFilter == FilterGenre && (selectedGenre is null || !genres.Contains(selectedGenre)))
                SelectedFilter = FilterAll;

            await LoadSourceAsync();
            ApplySearch();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo cargar la biblioteca: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadSourceAsync()
    {
        sourceBooks = SelectedFilter switch
        {
            FilterRead => await database.GetReadBooksAsync(),
            FilterUnread => await database.GetUnreadBooksAsync(),
            FilterGenre when !string.IsNullOrEmpty(selectedGenre) => await database.GetBooksByGenreAsync(selectedGenre),
            _ => await database.GetBooksAsync()
        };
    }

    private void ApplySearch()
    {
        var text = SearchText.Trim();
        IEnumerable<Book> query = sourceBooks;
        if (text.Length > 0)
            query = query.Where(b =>
                b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(text, StringComparison.OrdinalIgnoreCase));

        Books.Clear();
        foreach (var b in query) Books.Add(b);
        RaiseCounters();
        BooksReloaded?.Invoke(this, EventArgs.Empty);
    }

    private async Task ApplyFilterAsync(string filter)
    {
        try
        {
            IsBusy = true;
            if (filter != FilterGenre) { selectedGenre = null; OnPropertyChanged(nameof(SelectedGenre)); }
            SelectedFilter = filter;
            await LoadSourceAsync();
            ApplySearch();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo filtrar: {ex.Message}");
        }
        finally { IsBusy = false; }
    }

    private async Task FilterByGenreAsync(string? genre)
    {
        if (string.IsNullOrEmpty(genre)) return;
        selectedGenre = genre;
        OnPropertyChanged(nameof(SelectedGenre));
        await ApplyFilterAsync(FilterGenre);
    }

    // Acciones
    private async Task AddBookAsync()
    {
        try { await Shell.Current.GoToAsync("addbook"); }
        catch (Exception ex) { await DialogHelper.ShowErrorAsync(ex.Message); }
    }

    private async Task ViewDetailsAsync(Book? book)
    {
        if (book is null) return;
        try { await Shell.Current.GoToAsync($"bookdetail?BookId={book.Id}"); }
        catch (Exception ex) { await DialogHelper.ShowErrorAsync(ex.Message); }
    }

    private async Task ToggleReadAsync(Book? book)
    {
        if (book is null) return;
        try
        {
            await database.UpdateReadStatusAsync(book.Id, !book.IsRead);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo actualizar el libro: {ex.Message}");
        }
    }

    private async Task DeleteBookAsync(Book? book)
    {
        if (book is null) return;
        if (!await DialogHelper.ConfirmAsync("Eliminar libro", $"¿Seguro que quieres eliminar \"{book.Title}\"?", "Eliminar", "Cancelar"))
            return;
        try
        {
            await database.DeleteBookAsync(book);
            await LoadAsync();
            await DialogHelper.ShowSuccessAsync("Libro eliminado de tu biblioteca.");
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo eliminar: {ex.Message}");
        }
    }
}

