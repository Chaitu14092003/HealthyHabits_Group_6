using HealthyHabits.Data;
using HealthyHabits.Services;
using HealthyHabits.ViewModels;
using HealthyHabits.Views;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using CommunityToolkit.Maui;
using System.IO;

namespace HealthyHabits;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts => {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Register database and services
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "healthyhabits.db3");
        builder.Services.AddSingleton(new HabitDatabase(dbPath));

        // Repositories / services
        builder.Services.AddSingleton<IHabitRepository, HabitRepository>();
        // Register Android-specific notification service implementation if available
#if ANDROID
        builder.Services.AddSingleton<INotificationService, Platforms.Android.AndroidNotificationService>();
#else
        builder.Services.AddSingleton<INotificationService, NotificationService>();
#endif

        // ViewModels
        builder.Services.AddSingleton<HabitListViewModel>();
        builder.Services.AddTransient<AddEditHabitViewModel>();
        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<DailyCheckViewModel>();
        builder.Services.AddSingleton<ProgressViewModel>();

        // Views
        builder.Services.AddSingleton<HabitListPage>();
        builder.Services.AddTransient<AddEditHabitPage>();
        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<DailyCheckPage>();
        builder.Services.AddSingleton<ProgressPage>();

        return builder.Build();
    }
}
