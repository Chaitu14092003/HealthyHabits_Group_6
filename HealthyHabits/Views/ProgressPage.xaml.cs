using HealthyHabits.ViewModels;
using Microsoft.Maui.Controls;

namespace HealthyHabits.Views;

public partial class ProgressPage : ContentPage
{
    ProgressViewModel vm;
    public ProgressPage(ProgressViewModel viewModel)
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
