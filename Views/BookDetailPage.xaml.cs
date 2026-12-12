using ProyectoFinal_CandelariaPereyra.ViewModels;

namespace ProyectoFinal_CandelariaPereyra.Views;

public partial class BookDetailPage : ContentPage
{
    public BookDetailPage(BookDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;   // conecta el ViewModel
    }
}
