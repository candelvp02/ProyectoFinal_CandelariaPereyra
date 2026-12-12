using ProyectoFinal_CandelariaPereyra.ViewModels;

namespace ProyectoFinal_CandelariaPereyra.Views;

public partial class LibraryPage : ContentPage
{
    private readonly LibraryViewModel viewModel;

    public LibraryPage(LibraryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = this.viewModel = viewModel;
        viewModel.BooksReloaded += (_, _) => { if (viewModel.Books.Count > 0) BooksList.ScrollTo(0, position: ScrollToPosition.Start, animate: false); };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();      // recarga la lista
    }
}

