using CommunityToolkit.Mvvm.Input;
using HealthyHabits.Models;
using HealthyHabits.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace HealthyHabits.ViewModels
{
    public partial class HabitListViewModel : BaseViewModel
    {
        private readonly IHabitRepository _repo;

        public ObservableCollection<Habit> Habits { get; } = new();

        public HabitListViewModel(IHabitRepository repo)
        {
            Title = "Habits";
            _repo = repo;
        }

        [RelayCommand]
        public async Task LoadHabitsAsync()
        {
            if (IsBusy) return;
            
            try
            {
                IsBusy = true;
                Habits.Clear();
                var list = await _repo.GetHabitsAsync();
                foreach (var h in list) Habits.Add(h);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to load habits: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task AddHabitAsync()
        {
            await Shell.Current.GoToAsync(nameof(HealthyHabits.Views.AddEditHabitPage));
        }

        [RelayCommand]
        public async Task EditHabitAsync(Habit habit)
        {
            if (habit == null) return;
            await Shell.Current.GoToAsync($"{nameof(HealthyHabits.Views.AddEditHabitPage)}?habitId={habit.Id}");
        }

        [RelayCommand]
        public async Task DeleteHabitAsync(Habit habit)
        {
            if (habit == null) return;
            
            try
            {
                bool confirm = await Shell.Current.DisplayAlertAsync(
                    "Delete Habit", 
                    $"Are you sure you want to delete '{habit.Name}'?", 
                    "Delete", "Cancel");
                    
                if (!confirm) return;

                IsBusy = true;
                await _repo.DeleteHabitAsync(habit);
                await LoadHabitsAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to delete habit: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
