using ProyectoFinal_CandelariaPereyra.ViewModels;

namespace ProyectoFinal_CandelariaPereyra.Views;

public partial class AddBookPage : ContentPage
{
    private readonly AddBookViewModel viewModel;

    public AddBookPage(AddBookViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = this.viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }
}
