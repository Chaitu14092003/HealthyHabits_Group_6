using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthyHabits.Models;
using HealthyHabits.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace HealthyHabits.ViewModels
{
    public partial class DailyCheckViewModel : BaseViewModel
    {
        private readonly IHabitRepository _repo;
        private readonly INotificationService _notifications;

        public ObservableCollection<Habit> Habits { get; } = new();

        public DailyCheckViewModel(IHabitRepository repo, INotificationService notifications)
        {
            _repo = repo;
            _notifications = notifications;
            Title = "Daily Check-In";
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                Habits.Clear();
                var list = await _repo.GetHabitsAsync();
                foreach (var h in list) Habits.Add(h);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task ToggleStatusAsync(Habit habit)
        {
            if (habit == null) return;
            var today = DateTime.UtcNow.Date;
            var checkIn = await _repo.GetCheckInAsync(habit.Id, today);
            if (checkIn == null)
            {
                checkIn = new HabitCheckIn { HabitId = habit.Id, Date = today, Completed = true };
            }
            else
            {
                checkIn.Completed = !checkIn.Completed;
            }

            await _repo.SaveCheckInAsync(checkIn);
            await LoadAsync();
        }
    }
}
