using HealthyHabits.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyHabits.Services
{
    public interface IHabitRepository
    {
        Task<List<Habit>> GetHabitsAsync();
        Task<Habit?> GetHabitAsync(int id);
        Task SaveHabitAsync(Habit habit);
        Task DeleteHabitAsync(Habit habit);

        Task<List<HabitCheckIn>> GetCheckInsForHabitAsync(int habitId);
        Task<HabitCheckIn?> GetCheckInAsync(int habitId, DateTime date);
        Task SaveCheckInAsync(HabitCheckIn checkIn);
    }
}
