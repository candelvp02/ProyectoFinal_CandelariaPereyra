using ProyectoFinal_CandelariaPereyra.ViewModels;

namespace ProyectoFinal_CandelariaPereyra.Views;

public partial class SearchPage : ContentPage
{
    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
