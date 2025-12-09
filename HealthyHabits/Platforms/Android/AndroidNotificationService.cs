using System;
using Android.Content;
using HealthyHabits.Services;

namespace HealthyHabits.Platforms.Android
{
    public class AndroidNotificationService : INotificationService
    {
        const int REQUEST_CODE = 1000;
        const string ACTION = "HEALTHY_HABITS_NOTIFICATION";

        public void ScheduleDailyReminder(string title, string message, int hour, int minute)
        {
            var context = global::Android.App.Application.Context;
            var intent = new global::Android.Content.Intent(context, typeof(NotificationPublisher));
            intent.SetAction(ACTION);
            intent.PutExtra("title", title);
            intent.PutExtra("message", message);

            var flags = global::Android.App.PendingIntentFlags.UpdateCurrent;
#if ANDROID_31_OR_GREATER
            flags |= global::Android.App.PendingIntentFlags.Immutable;
#endif
            var pending = global::Android.App.PendingIntent.GetBroadcast(context, REQUEST_CODE, intent, flags);

            var alarmManager = (global::Android.App.AlarmManager)context.GetSystemService(global::Android.Content.Context.AlarmService);

            var now = DateTime.Now;
            var scheduled = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);
            if (scheduled <= now)
                scheduled = scheduled.AddDays(1);

            var triggerMillis = (long)(scheduled.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalMilliseconds;

            // Use SetExactAndAllowWhileIdle for API >= 23, otherwise SetRepeating
            if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.M)
            {
                alarmManager.SetExactAndAllowWhileIdle(global::Android.App.AlarmType.RtcWakeup, triggerMillis, pending);
            }
            else
            {
                alarmManager.Set(global::Android.App.AlarmType.RtcWakeup, triggerMillis, pending);
            }

            // Also set a repeating alarm as a fallback for subsequent days (not guaranteed exact)
            try
            {
                alarmManager.SetInexactRepeating(global::Android.App.AlarmType.RtcWakeup, triggerMillis, global::Android.App.AlarmManager.IntervalDay, pending);
            }
            catch
            {
                // ignored
            }
        }

        public void CancelAll()
        {
            var context = global::Android.App.Application.Context;
            var intent = new global::Android.Content.Intent(context, typeof(NotificationPublisher));
            intent.SetAction(ACTION);
            var flags = global::Android.App.PendingIntentFlags.UpdateCurrent;
#if ANDROID_31_OR_GREATER
            flags |= global::Android.App.PendingIntentFlags.Immutable;
#endif
            var pending = global::Android.App.PendingIntent.GetBroadcast(context, REQUEST_CODE, intent, flags);
            var alarmManager = (global::Android.App.AlarmManager)context.GetSystemService(global::Android.Content.Context.AlarmService);
            alarmManager.Cancel(pending);
        }
    }
}
