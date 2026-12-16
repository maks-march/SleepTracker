using SleepTracker.Models;
using SleepTracker.Services;

namespace SleepTracker.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        ReminderSwitch.IsToggled = SleepStore.Instance.ReminderEnabled;
        UpdateReminderInfo();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateReminderInfo();
    }

    /// <summary>Показать среднее время просыпания под переключателем.</summary>
    private void UpdateReminderInfo()
    {
        var time = ReminderService.AverageWakeTime(SleepStore.Instance.Entries);
        ReminderInfoLabel.Text = $"Каждый день в {time:hh\\:mm} — по среднему времени просыпания";
    }

    /// <summary>Включить напоминание: запросить разрешение, запланировать на среднее время просыпания.</summary>
    private async void OnReminderToggled(object? sender, ToggledEventArgs e)
    {
        if (e.Value)
        {
            var granted = await ReminderService.EnsurePermissionAsync();
            if (!granted)
            {
                // Без разрешения переключатель возвращается назад.
                ReminderSwitch.IsToggled = false;
                return;
            }
            SleepStore.Instance.ReminderEnabled = true;
            ReminderService.Schedule(ReminderService.AverageWakeTime(SleepStore.Instance.Entries));
        }
        else
        {
            SleepStore.Instance.ReminderEnabled = false;
            ReminderService.Cancel();
        }
    }

    /// <summary>Удалить все записи из хранилища.</summary>
    private void OnClearAllTapped(object? sender, TappedEventArgs e) =>
        SleepStore.Instance.Entries.Clear();
}
