using SleepTracker.Models;
using SleepTracker.Views;

namespace SleepTracker.Pages;

public partial class AnalyticsPage : ContentPage
{
    private StatsPeriod _period = StatsPeriod.Week;
    private readonly SleepChart _chart = new();

    public AnalyticsPage()
    {
        InitializeComponent();
        ChartArea.Drawable = _chart;
        UpdatePeriodButtons();
        Refresh();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    private void OnWeekClicked(object? sender, EventArgs e) => SetPeriod(StatsPeriod.Week);
    private void OnMonthClicked(object? sender, EventArgs e) => SetPeriod(StatsPeriod.Month);
    private void OnYearClicked(object? sender, EventArgs e) => SetPeriod(StatsPeriod.Year);

    private void SetPeriod(StatsPeriod period)
    {
        _period = period;
        UpdatePeriodButtons();
        Refresh();
    }

    /// <summary>Активный период — акцентная кнопка, остальные приглушены.</summary>
    private void UpdatePeriodButtons()
    {
        var accent = (Color)Application.Current!.Resources["Accent"];
        var surface = (Color)Application.Current!.Resources["NightSurfaceVariant"];
        var secondary = (Color)Application.Current!.Resources["TextSecondary"];

        Button[] buttons = { WeekButton, MonthButton, YearButton };
        StatsPeriod[] periods = { StatsPeriod.Week, StatsPeriod.Month, StatsPeriod.Year };
        for (var i = 0; i < buttons.Length; i++)
        {
            var active = periods[i] == _period;
            buttons[i].BackgroundColor = active ? accent : surface;
            buttons[i].TextColor = active ? (Color)Application.Current!.Resources["NightBackground"] : secondary;
            buttons[i].CornerRadius = 12;
        }
    }

    /// <summary>Пересчитать график, сводку и пустое состояние.</summary>
    private void Refresh()
    {
        var summary = SleepStats.BuildSummary(SleepStore.Instance.Entries.ToList(), _period);

        ChartTitleLabel.Text = _period == StatsPeriod.Year
            ? "Средний сон за ночь по месяцам, ч"
            : "Сон по дням, ч";
        NoDataLabel.IsVisible = !summary.HasData;

        ChartArea.IsVisible = summary.HasData;
        Legend.IsVisible = summary.HasData;
        _chart.Points = summary.Points;
        ChartArea.Invalidate();

        AvgSleepLabel.Text = summary.HasData ? SleepStats.FormatHours(summary.AvgSleepHours) : "—";
        AvgQualityLabel.Text = summary.HasData ? $"{summary.AvgQuality:0.0} / 10" : "—";
        AvgFallAsleepLabel.Text = summary.HasData ? SleepStats.FormatMinutes((int)Math.Round(summary.AvgFallAsleepMinutes)) : "—";
        NightsLabel.Text = summary.EntryCount.ToString();
        BestNightLabel.Text = summary.HasData ? SleepStats.FormatHours(summary.BestNightHours) : "—";
    }

}
