namespace HealthyHabits.Services
{
    public interface INotificationService
    {
        void ScheduleDailyReminder(string title, string message, int hour, int minute);
        void CancelAll();
    }
}
