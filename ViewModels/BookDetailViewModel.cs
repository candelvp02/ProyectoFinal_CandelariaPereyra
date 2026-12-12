using System.Windows.Input;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Models;
using ProyectoFinal_CandelariaPereyra.Services;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

// Detalle de un libro
[QueryProperty(nameof(BookId), "BookId")]
public class BookDetailViewModel : BookFormViewModelBase
{
    private readonly DatabaseService database;
    private Book? book;

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public BookDetailViewModel(DatabaseService database)
    {
        this.database = database;
        SaveCommand = new RelayCommand(async () => await SaveAsync());
        DeleteCommand = new RelayCommand(async () => await DeleteAsync());
    }

    private string bookId = "";
    public string BookId
    {
        get => bookId;
        set
        {
            bookId = value;
            _ = LoadAsync();                 // carga el libro
        }
    }

    private string dateAddedText = "";
    public string DateAddedText { get => dateAddedText; private set => SetProperty(ref dateAddedText, value); }

    public async Task LoadAsync()
    {
        if (!int.TryParse(bookId, out var id)) return;
        try
        {
            IsBusy = true;
            book = await database.GetBookAsync(id);
            if (book is null)
            {
                await DialogHelper.ShowErrorAsync("No se encontró el libro.");
                await GoBackAsync();
                return;
            }
            FillFrom(book);
            DateAddedText = $"Agregado el {book.DateAdded:dd/MM/yyyy}";
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo cargar el libro: {ex.Message}");
        }
        finally { IsBusy = false; }
    }

    private async Task SaveAsync()
    {
        if (book is null) return;
        var edited = new Book { Id = book.Id, DateAdded = book.DateAdded };
        if (!TryApplyTo(edited)) return;

        try
        {
            IsBusy = true;
            var other = string.IsNullOrEmpty(edited.ISBN) ? null : await database.GetBookByIsbnAsync(edited.ISBN);
            if (other is not null && other.Id != edited.Id)
            {
                ErrorMessage = "Otro libro de tu biblioteca ya tiene ese ISBN.";
                return;
            }
            await database.SaveBookAsync(edited);
            book = edited;
            await DialogHelper.ShowSuccessAsync("Cambios guardados.");
            await GoBackAsync();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo guardar: {ex.Message}");
        }
        finally { IsBusy = false; }
    }

    private async Task DeleteAsync()
    {
        if (book is null) return;
        if (!await DialogHelper.ConfirmAsync("Eliminar libro", $"¿Seguro que quieres eliminar \"{book.Title}\"?", "Eliminar", "Cancelar"))
            return;
        try
        {
            IsBusy = true;
            await database.DeleteBookAsync(book);
            await DialogHelper.ShowSuccessAsync("Libro eliminado.");
            await GoBackAsync();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo eliminar: {ex.Message}");
        }
        finally { IsBusy = false; }
    }
}
