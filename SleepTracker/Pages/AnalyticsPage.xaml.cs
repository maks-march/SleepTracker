using SleepTracker.Models;

namespace SleepTracker.Pages;

public partial class AnalyticsPage : ContentPage
{
    private StatsPeriod _period = StatsPeriod.Week;

    public AnalyticsPage()
    {
        InitializeComponent();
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
        var primary = (Color)Application.Current!.Resources["TextPrimary"];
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

        BuildChart(summary.Points);

        AvgSleepLabel.Text = summary.HasData ? SleepStats.FormatHours(summary.AvgSleepHours) : "—";
        AvgQualityLabel.Text = summary.HasData ? $"{summary.AvgQuality:0.0} / 10" : "—";
        AvgFallAsleepLabel.Text = summary.HasData ? SleepStats.FormatMinutes((int)Math.Round(summary.AvgFallAsleepMinutes)) : "—";
        NightsLabel.Text = summary.EntryCount.ToString();
        BestNightLabel.Text = summary.HasData ? SleepStats.FormatHours(summary.BestNightHours) : "—";
    }

    /// <summary>Столбики графика: высота пропорциональна часам сна.</summary>
    private void BuildChart(List<ChartPoint> points)
    {
        ChartArea.Children.Clear();
        const double maxHeight = 130;
        var maxHours = points.Count == 0 ? 0 : points.Max(p => p.Hours);
        if (maxHours <= 0) return;

        var barWidth = points.Count > 12 ? 6 : 22;
        var labelEvery = points.Count > 14 ? points.Count / 7 : 1;

        for (var i = 0; i < points.Count; i++)
        {
            var point = points[i];
            var column = new VerticalStackLayout
            {
                Spacing = 4,
                WidthRequest = Math.Max(barWidth + 8, 14),
                VerticalOptions = LayoutOptions.End,
            };
            column.Add(new BoxView
            {
                Color = (Color)Application.Current!.Resources["Accent"],
                CornerRadius = 3,
                WidthRequest = barWidth,
                HeightRequest = Math.Max(point.Hours / maxHours * maxHeight, 0.1),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.End,
            });
            column.Add(new Label
            {
                Text = i % labelEvery == 0 ? point.Label : "",
                FontSize = 9,
                TextColor = (Color)Application.Current!.Resources["TextSecondary"],
                HorizontalTextAlignment = TextAlignment.Center,
            });
            ChartArea.Add(column);
        }
    }
}
