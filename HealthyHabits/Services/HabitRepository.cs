using HealthyHabits.Data;
using HealthyHabits.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyHabits.Services
{
    public class HabitRepository : IHabitRepository
    {
        private readonly HabitDatabase _db;

        public HabitRepository(HabitDatabase db)
        {
            _db = db;
        }

        public Task DeleteHabitAsync(Habit habit) => _db.DeleteHabitAsync(habit);
        public async Task<Habit?> GetHabitAsync(int id) => await _db.GetHabitAsync(id);
        public Task<List<Habit>> GetHabitsAsync() => _db.GetHabitsAsync();
        public Task<List<HabitCheckIn>> GetCheckInsForHabitAsync(int habitId) => _db.GetCheckInsForHabitAsync(habitId);
        public async Task<HabitCheckIn?> GetCheckInAsync(int habitId, DateTime date) => await _db.GetCheckInAsync(habitId, date);

        public async Task SaveCheckInAsync(HabitCheckIn checkIn)
        {
            await _db.SaveCheckInAsync(checkIn);

            var habit = await _db.GetHabitAsync(checkIn.HabitId);
            if (habit != null)
            {
                if (checkIn.Completed)
                {
                    var yesterday = (DateTime.UtcNow.Date).AddDays(-1);
                    if (habit.LastCheckedAt.HasValue && habit.LastCheckedAt.Value.Date == yesterday)
                    {
                        habit.Streak += 1;
                    }
                    else
                    {
                        if (!(habit.LastCheckedAt.HasValue && habit.LastCheckedAt.Value.Date == DateTime.UtcNow.Date))
                            habit.Streak = 1;
                    }
                    habit.LastCheckedAt = DateTime.UtcNow;
                }
                else
                {
                    habit.Streak = 0;
                    habit.LastCheckedAt = DateTime.UtcNow;
                }

                await _db.SaveHabitAsync(habit);
            }
        }

        public Task SaveHabitAsync(Habit habit) => _db.SaveHabitAsync(habit);
    }
}
