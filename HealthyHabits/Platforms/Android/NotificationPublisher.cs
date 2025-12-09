using Android.App;
using Android.Content;
using AndroidX.Core.App;

namespace HealthyHabits.Platforms.Android
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    public class NotificationPublisher : BroadcastReceiver
    {
        public override void OnReceive(Context? context, Intent? intent)
        {
            if (context == null || intent == null) return;
            var title = intent.GetStringExtra("title") ?? "Reminder";
            var message = intent.GetStringExtra("message") ?? string.Empty;

            var notificationManager = NotificationManager.FromContext(context);
            var channelId = "healthyhabits_channel";

            if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.O)
            {
                var channel = new NotificationChannel(channelId, "Healthy Habits", NotificationImportance.Default);
                notificationManager.CreateNotificationChannel(channel);
            }

            var builder = new NotificationCompat.Builder(context, channelId)
                .SetContentTitle(title)
                .SetContentText(message)
                .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)
                .SetAutoCancel(true);

            NotificationManagerCompat.From(context).Notify(1001, builder.Build());
        }
    }
}
