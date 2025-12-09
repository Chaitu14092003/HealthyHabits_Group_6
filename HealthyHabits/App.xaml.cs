#nullable enable
using HealthyHabits.Views;
using Microsoft.Maui.Controls;

namespace HealthyHabits;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Ensure Shell is set as the main page for non-Windows platforms
        MainPage = new AppShell();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "Healthy Habits"
        };
    }
}
