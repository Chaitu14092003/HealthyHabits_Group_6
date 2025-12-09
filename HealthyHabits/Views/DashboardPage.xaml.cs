using HealthyHabits.ViewModels;
using Microsoft.Maui.Controls;

namespace HealthyHabits.Views;

public partial class DashboardPage : ContentPage
{
    DashboardViewModel vm;
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vm.LoadAsync();
    }
}
