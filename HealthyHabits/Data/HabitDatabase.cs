using Microsoft.EntityFrameworkCore;
using HealthyHabits.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace HealthyHabits.Data
{
    public class HabitDatabase : DbContext
    {
        private readonly string _databasePath;

        public HabitDatabase(string databasePath)
        {
            _databasePath = databasePath;
            Database.EnsureCreated();
        }

        public DbSet<Habit> Habits { get; set; } = null!;
        public DbSet<HabitCheckIn> HabitCheckIns { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={_databasePath}");
        }

        public async Task<List<Habit>> GetHabitsAsync() => await Habits.ToListAsync();
        
        public async Task<Habit?> GetHabitAsync(int id) => await Habits.FirstOrDefaultAsync(h => h.Id == id);
        
        public async Task<int> SaveHabitAsync(Habit habit)
        {
            if (habit.Id == 0)
            {
                Habits.Add(habit);
            }
            else
            {
                Habits.Update(habit);
            }
            return await SaveChangesAsync();
        }
        
        public async Task<int> DeleteHabitAsync(Habit habit)
        {
            Habits.Remove(habit);
            return await SaveChangesAsync();
        }

        public async Task<List<HabitCheckIn>> GetCheckInsForHabitAsync(int habitId) => 
            await HabitCheckIns.Where(c => c.HabitId == habitId).OrderByDescending(c => c.Date).ToListAsync();
            
        public async Task<HabitCheckIn?> GetCheckInAsync(int habitId, DateTime date) => 
            await HabitCheckIns.FirstOrDefaultAsync(c => c.HabitId == habitId && c.Date == date.Date);
            
        public async Task<int> SaveCheckInAsync(HabitCheckIn checkIn)
        {
            if (checkIn.Id == 0)
            {
                HabitCheckIns.Add(checkIn);
            }
            else
            {
                HabitCheckIns.Update(checkIn);
            }
            return await SaveChangesAsync();
        }
    }
}
