using ProyectoFinal_CandelariaPereyra.ViewModels;

namespace ProyectoFinal_CandelariaPereyra.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel viewModel;

    public StatisticsPage(StatisticsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = this.viewModel = viewModel;
        viewModel.ChartInvalidated += (_, _) => ChartView.Invalidate();   // redibuja el gráfico
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Application.Current is { } app) app.RequestedThemeChanged += OnThemeChanged;
        await viewModel.LoadAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Application.Current is { } app) app.RequestedThemeChanged -= OnThemeChanged;
    }

    private void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => viewModel.RefreshTheme();
}
