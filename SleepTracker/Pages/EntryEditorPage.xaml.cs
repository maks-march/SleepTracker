using SleepTracker.Models;

namespace SleepTracker.Pages;

public partial class EntryEditorPage : ContentPage
{
    public EntryEditorPage()
    {
        InitializeComponent();

        var now = DateTime.Now;
        BedDatePicker.Date = now.AddDays(-1).Date;
        BedTimePicker.Time = new TimeSpan(23, 0, 0);
        WakeDatePicker.Date = now.Date;
        WakeTimePicker.Time = new TimeSpan(7, 0, 0);
        FallAsleepSlider.Value = 15;
        QualitySlider.Value = 7;

        FallAsleepSlider.ValueChanged += (_, _) => UpdateLabels();
        QualitySlider.ValueChanged += (_, _) => UpdateLabels();
        UpdateLabels();
    }

    /// <summary>Закрыть форму без сохранения.</summary>
    private async void OnCancelClicked(object? sender, EventArgs e) =>
        await Navigation.PopModalAsync();

    /// <summary>Подписи к слайдерам показывают текущие значения.</summary>
    private void UpdateLabels()
    {
        FallAsleepLabel.Text = $"Сколько засыпал: {(int)FallAsleepSlider.Value} мин";
        QualityLabel.Text = $"Оценка сна: {(int)QualitySlider.Value} / 10";
    }

    /// <summary>Проверить данные, сохранить запись в хранилище и закрыть окно.</summary>
    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var bed = BedDatePicker.Date + BedTimePicker.Time;
        var wake = WakeDatePicker.Date + WakeTimePicker.Time;

        if (wake <= bed || wake == null || bed == null)
        {
            ErrorLabel.Text = "Время пробуждения должно быть позже отхода ко сну";
            ErrorLabel.IsVisible = true;
            return;
        }
        

        SleepStore.Instance.Add(new SleepEntry
        {
            BedTime = bed.Value,
            WakeTime = wake.Value,
            FallAsleepMinutes = (int)FallAsleepSlider.Value,
            Quality = (int)QualitySlider.Value,
            Note = NoteEntry.Text?.Trim() ?? "",
        });

        await Navigation.PopModalAsync();
    }
}
