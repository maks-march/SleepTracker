using SleepTracker.Models;

namespace SleepTracker.Pages;

public partial class JournalPage : ContentPage
{
    public JournalPage()
    {
        InitializeComponent();

        // Пока только интерфейс: демо-записи для проверки вёрстки.
        EntriesView.ItemsSource = new List<SleepEntry>
        {
            new()
            {
                Id = 1,
                BedTime = new DateTime(2027, 3, 16, 23, 40, 0),
                WakeTime = new DateTime(2027, 3, 17, 7, 15, 0),
                FallAsleepMinutes = 15,
                Quality = 8,
                Note = "Кофе вечером, просыпался один раз",
            },
            new()
            {
                Id = 2,
                BedTime = new DateTime(2027, 3, 15, 23, 10, 0),
                WakeTime = new DateTime(2027, 3, 16, 6, 50, 0),
                FallAsleepMinutes = 25,
                Quality = 6,
                Note = "",
            },
        };
        EmptyView.IsVisible = false;
    }
}
