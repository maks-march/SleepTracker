#if ANDROID
using Android.App;
using Android.Content;
#endif

namespace SleepTracker.Services;

/// <summary>Утреннее напоминание по среднему времени просыпания.</summary>
public static class ReminderService
{
    /// <summary>Время по умолчанию, пока записей нет.</summary>
    public static readonly TimeSpan DefaultWakeTime = new(8, 0, 0);

    private const int RequestCode = 0;

#if ANDROID
    private const string ChannelId = "wake_reminder";
#endif

    /// <summary>Среднее время просыпания по последним 14 ночам.</summary>
    public static TimeSpan AverageWakeTime(IReadOnlyList<Models.SleepEntry> entries)
    {
        var recent = entries.Take(14).ToList();
        if (recent.Count == 0) return DefaultWakeTime;
        var average = recent.Average(e => e.WakeTime.TimeOfDay.TotalMinutes);
        return TimeSpan.FromMinutes(Math.Round(average));
    }

#if ANDROID
    /// <summary>Запросить разрешение на уведомления (Android 13+), только в момент включения.</summary>
    public static async Task<bool> EnsurePermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.PostNotifications>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.PostNotifications>();
        return status == PermissionStatus.Granted;
    }

    /// <summary>Включить ежедневное напоминание в заданное время.</summary>
    public static void Schedule(TimeSpan time)
    {
        var context = Android.App.Application.Context;
        var alarm = context.GetSystemService(Context.AlarmService) as AlarmManager;
        if (alarm is null) return;

        var next = DateTime.Now.Date + time;
        if (next <= DateTime.Now) next = next.AddDays(1);
        var triggerAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                        + (long)(next - DateTime.Now).TotalMilliseconds;

        alarm.SetInexactRepeating(AlarmType.RtcWakeup, triggerAt,
            AlarmManager.IntervalDay, BuildPendingIntent(context));
    }

    /// <summary>Выключить напоминание.</summary>
    public static void Cancel()
    {
        var context = Android.App.Application.Context;
        var alarm = context.GetSystemService(Context.AlarmService) as AlarmManager;
        if (alarm is null) return;
        alarm.Cancel(BuildPendingIntent(context));
    }

    private static PendingIntent BuildPendingIntent(Context context)
    {
        var intent = new Intent(context, typeof(Platforms.ReminderReceiver));
        return PendingIntent.GetBroadcast(context, RequestCode, intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }
#else
    /// <summary>На других платформах разрешение не требуется.</summary>
    public static Task<bool> EnsurePermissionAsync() => Task.FromResult(true);

    /// <summary>На других платформах напоминание пока не планируется.</summary>
    public static void Schedule(TimeSpan time) { }

    /// <summary>На других платформах отменять нечего.</summary>
    public static void Cancel() { }
#endif
}
