using Microsoft.Maui.Controls;
using HealthyHabits.Views;

namespace HealthyHabits;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Register routes for navigation
        Routing.RegisterRoute(nameof(AddEditHabitPage), typeof(AddEditHabitPage));
    }
}
