using System.Windows.Input;
using System.Collections.ObjectModel;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Models;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

// Formulario compartido
public abstract class BookFormViewModelBase : ViewModelBase
{
    public ObservableCollection<string> Genres { get; } = new(BookCatalog.Genres);

    public ICommand SetRatingCommand { get; }
    public ICommand CancelCommand { get; }

    protected BookFormViewModelBase()
    {
        SetRatingCommand = new RelayCommand<string>(s =>
        {
            if (int.TryParse(s, out var n))
                Rating = (Rating == n) ? 0 : n;          // pone o quita estrellas
        });
        CancelCommand = new RelayCommand(async () => await GoBackAsync());
    }

    private string title = "";
    public string Title { get => title; set => SetProperty(ref title, value); }

    private string author = "";
    public string Author { get => author; set => SetProperty(ref author, value); }

    private string isbn = "";
    public string ISBN { get => isbn; set => SetProperty(ref isbn, value); }

    private string yearText = "";
    public string YearText { get => yearText; set => SetProperty(ref yearText, value); }

    private string? genre;
    public string? Genre { get => genre; set => SetProperty(ref genre, value); }

    private string pagesText = "";
    public string PagesText { get => pagesText; set => SetProperty(ref pagesText, value); }

    private string coverUrl = "";
    public string CoverUrl
    {
        get => coverUrl;
        set { if (SetProperty(ref coverUrl, value)) OnPropertyChanged(nameof(HasCover)); }
    }
    public bool HasCover => !string.IsNullOrWhiteSpace(CoverUrl);

    private bool isRead;
    public bool IsRead { get => isRead; set => SetProperty(ref isRead, value); }

    private int rating;
    public int Rating
    {
        get => rating;
        set { if (SetProperty(ref rating, Math.Clamp(value, 0, 5))) OnPropertyChanged(nameof(RatingText)); }
    }
    public string RatingText => Rating == 0 ? "Sin calificar" : $"{Rating} / 5";

    private string notes = "";
    public string Notes { get => notes; set => SetProperty(ref notes, value); }

    private string? errorMessage;
    public string? ErrorMessage
    {
        get => errorMessage;
        protected set { if (SetProperty(ref errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    protected void EnsureGenreListed(string? g)
    {
        if (!string.IsNullOrWhiteSpace(g) && !Genres.Contains(g)) Genres.Add(g);
    }

    protected void FillFrom(Book b)
    {
        Title = b.Title; Author = b.Author; ISBN = b.ISBN;
        YearText = b.Year == 0 ? "" : b.Year.ToString();
        PagesText = b.Pages == 0 ? "" : b.Pages.ToString();
        EnsureGenreListed(b.Genre);
        Genre = b.Genre;
        CoverUrl = b.CoverUrl; IsRead = b.IsRead; Rating = b.Rating; Notes = b.Notes;
    }

    // Copia y valida el formulario
    protected bool TryApplyTo(Book target)
    {
        if (!BookValidator.TryParseInt(YearText, out var year)) { ErrorMessage = "El año debe ser un número."; return false; }
        if (!BookValidator.TryParseInt(PagesText, out var pages)) { ErrorMessage = "Las páginas deben ser un número."; return false; }

        target.Title = Title?.Trim() ?? "";
        target.Author = Author?.Trim() ?? "";
        target.ISBN = (ISBN ?? "").Replace(" ", "").Trim();
        target.Year = year;
        target.Pages = pages;
        target.Genre = Genre ?? "";
        target.CoverUrl = CoverUrl?.Trim() ?? "";
        target.IsRead = IsRead;
        target.Rating = Rating;
        target.Notes = Notes?.Trim() ?? "";

        ErrorMessage = BookValidator.Validate(target);
        return ErrorMessage is null;
    }

    protected static async Task GoBackAsync()
    {
        try { await Shell.Current.GoToAsync(".."); }
        catch (Exception ex) { await DialogHelper.ShowErrorAsync(ex.Message); }
    }
}
