using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthyHabits.Models;
using HealthyHabits.Services;
using System.Threading.Tasks;
using System;

namespace HealthyHabits.ViewModels
{
    public partial class AddEditHabitViewModel : BaseViewModel
    {
        private readonly IHabitRepository _repo;

        public AddEditHabitViewModel(IHabitRepository repo)
        {
            _repo = repo;
            Name = string.Empty;
            Description = string.Empty;
            Frequency = string.Empty;
        }

        [ObservableProperty]
        string name;

        [ObservableProperty]
        string description;

        [ObservableProperty]
        string frequency;

        int habitId = 0;

        public async Task InitializeAsync(int? id = null)
        {
            if (id.HasValue)
            {
                habitId = id.Value;
                var h = await _repo.GetHabitAsync(habitId);
                if (h != null)
                {
                    Name = h.Name;
                    Description = h.Description;
                    Frequency = h.Frequency;
                }
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a habit name.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Frequency))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a frequency.", "OK");
                return;
            }

            try
            {
                IsBusy = true;
                var habit = new Habit
                {
                    Id = habitId,
                    Name = Name?.Trim(),
                    Description = Description?.Trim() ?? string.Empty,
                    Frequency = Frequency?.Trim(),
                    CreatedAt = habitId == 0 ? DateTime.UtcNow : DateTime.UtcNow // Keep original date for edits
                };

                await _repo.SaveHabitAsync(habit);
                await Shell.Current.GoToAsync("..", true);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Failed to save habit: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
