using System.Windows.Input;
using ProyectoFinal_CandelariaPereyra.Helpers;
using ProyectoFinal_CandelariaPereyra.Models;
using ProyectoFinal_CandelariaPereyra.Services;

namespace ProyectoFinal_CandelariaPereyra.ViewModels;

public class AddBookViewModel : BookFormViewModelBase
{
    private readonly DatabaseService database;

    public ICommand SaveCommand { get; }

    public AddBookViewModel(DatabaseService database)
    {
        this.database = database;
        SaveCommand = new RelayCommand(async () => await SaveAsync());
    }

    // Limpia el formulario
    public Task LoadAsync()
    {
        Title = Author = ISBN = YearText = PagesText = CoverUrl = Notes = "";
        Genre = null; IsRead = false; Rating = 0; ErrorMessage = null;
        return Task.CompletedTask;
    }

    private async Task SaveAsync()
    {
        var book = new Book { DateAdded = DateTime.Now };
        if (!TryApplyTo(book)) return;

        try
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(book.ISBN) && await database.GetBookByIsbnAsync(book.ISBN) is not null)
            {
                ErrorMessage = "Ya tienes un libro con ese ISBN en tu biblioteca.";
                return;
            }
            await database.SaveBookAsync(book);
            await DialogHelper.ShowSuccessAsync($"\"{book.Title}\" se agregó a tu biblioteca.");
            await GoBackAsync();
        }
        catch (Exception ex)
        {
            await DialogHelper.ShowErrorAsync($"No se pudo guardar el libro: {ex.Message}");
        }
        finally { IsBusy = false; }
    }
}
