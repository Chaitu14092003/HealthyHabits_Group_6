using System;
using Microsoft.Maui.ApplicationModel;

namespace HealthyHabits.Services
{
    public class NotificationService : INotificationService
    {
        public void ScheduleDailyReminder(string title, string message, int hour, int minute)
        {
#if ANDROID
            try
            {
                var androidService = new Platforms.Android.AndroidNotificationService();
                androidService.ScheduleDailyReminder(title, message, hour, minute);
            }
            catch
            {
                // fallback no-op
            }
#else
            // No-op on unsupported platforms in this demo
#endif
        }

        public void CancelAll()
        {
#if ANDROID
            try
            {
                var androidService = new Platforms.Android.AndroidNotificationService();
                androidService.CancelAll();
            }
            catch
            {
            }
#endif
        }
    }
}
