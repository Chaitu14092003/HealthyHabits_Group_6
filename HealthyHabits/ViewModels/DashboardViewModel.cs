using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthyHabits.Models;
using HealthyHabits.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyHabits.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly IHabitRepository _repo;

        public ObservableCollection<Habit> ActiveHabits { get; } = new();

        public DashboardViewModel(IHabitRepository repo)
        {
            _repo = repo;
            Title = "Dashboard";
        }

        [ObservableProperty]
        double completionRate;

        [ObservableProperty]
        int topStreak;

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                ActiveHabits.Clear();
                var list = await _repo.GetHabitsAsync();
                foreach (var h in list) ActiveHabits.Add(h);

                // Simple metrics
                TopStreak = ActiveHabits.Any() ? ActiveHabits.Max(h => h.Streak) : 0;
                // completion rate: percent of habits with streak > 0
                if (ActiveHabits.Any())
                {
                    var completed = ActiveHabits.Count(h => h.Streak > 0);
                    CompletionRate = (double)completed / ActiveHabits.Count * 100.0;
                }
                else
                {
                    CompletionRate = 0;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task GoToHabitsAsync()
        {
            await Shell.Current.GoToAsync("//Habits");
        }

        [RelayCommand]
        public async Task GoToCheckInAsync()
        {
            await Shell.Current.GoToAsync("//CheckIn");
        }
    }
}
