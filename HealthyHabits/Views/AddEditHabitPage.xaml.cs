using HealthyHabits.ViewModels;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using System;

namespace HealthyHabits.Views;

[QueryProperty(nameof(HabitId), "habitId")]
public partial class AddEditHabitPage : ContentPage
{
    AddEditHabitViewModel vm;
    
    public string HabitId { get; set; } = string.Empty;
    
    public AddEditHabitPage(AddEditHabitViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = vm = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            // If navigation passed an id via query property, initialize
            if (!string.IsNullOrEmpty(HabitId) && int.TryParse(HabitId, out int id))
            {
                vm.Title = "Edit Habit";
                await vm.InitializeAsync(id);
            }
            else
            {
                vm.Title = "Add Habit";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Failed to initialize: {ex.Message}", "OK");
        }
    }
}
