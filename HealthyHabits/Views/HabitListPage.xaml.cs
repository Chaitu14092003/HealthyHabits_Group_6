using HealthyHabits.Models;
using HealthyHabits.ViewModels;
using Microsoft.Maui.Controls;

namespace HealthyHabits.Views;

public partial class HabitListPage : ContentPage
{
    HabitListViewModel vm;
    public HabitListPage(HabitListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await vm.LoadHabitsCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Failed to load habits: {ex.Message}", "OK");
        }
    }
}
