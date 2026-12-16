#if ANDROID
using Android.App;
using Android.Content;
using AndroidX.Core.App;

namespace SleepTracker.Platforms;

/// <summary>Показывает утреннее напоминание о записи сна.</summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public class ReminderReceiver : BroadcastReceiver
{
    private const string ChannelId = "wake_reminder";

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null) return;

        var system = context.GetSystemService(Context.NotificationService) as NotificationManager;
        system?.CreateNotificationChannel(
            new NotificationChannel(ChannelId, "Напоминание о записи сна", NotificationImportance.Low));

        var notification = new NotificationCompat.Builder(context, ChannelId)
            .SetContentTitle("Запишите прошедшую ночь")
            .SetContentText("Дневник сна ждёт новую запись")
            .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)
            .SetAutoCancel(true)
            .SetPriority(NotificationCompat.PriorityLow)
            .Build();

        NotificationManagerCompat.From(context)?.Notify(1001, notification);
    }
}
#endif
