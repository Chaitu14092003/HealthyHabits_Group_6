using HealthyHabits.ViewModels;
using Microsoft.Maui.Controls;

namespace HealthyHabits.Views;

public partial class DailyCheckPage : ContentPage
{
    DailyCheckViewModel vm;
    public DailyCheckPage(DailyCheckViewModel viewModel)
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
