using System.Globalization;

namespace SleepTracker.Models;

/// <summary>Период аналитики.</summary>
public enum StatsPeriod { Week, Month, Year }

/// <summary>Один столбик графика.</summary>
public class ChartPoint
{
    public string Label { get; set; } = "";
    public double Hours { get; set; }
    public double Quality { get; set; }
    /// <summary>Высота столбика в пикселях, считается при отрисовке.</summary>
    public double BarHeight { get; set; }
}

/// <summary>Сводка за период.</summary>
public class PeriodSummary
{
    public List<ChartPoint> Points { get; set; } = new();
    public double AvgSleepHours { get; set; }
    public double AvgQuality { get; set; }
    public double AvgFallAsleepMinutes { get; set; }
    public int EntryCount { get; set; }
    public double BestNightHours { get; set; }
    public bool HasData => EntryCount > 0;
}

/// <summary>Расчёт аналитики по записям сна.</summary>
public static class SleepStats
{
    /// <summary>Сводка за период; записи группируются по дате пробуждения.</summary>
    public static PeriodSummary BuildSummary(IReadOnlyList<SleepEntry> entries, StatsPeriod period, DateTime? today = null)
    {
        var now = (today ?? DateTime.Now).Date;
        return period switch
        {
            StatsPeriod.Week => ByDays(entries, now, 7),
            StatsPeriod.Month => ByDays(entries, now, 30),
            _ => ByMonths(entries, now, 12),
        };
    }

    private static PeriodSummary ByDays(IReadOnlyList<SleepEntry> entries, DateTime today, int days)
    {
        var from = today.AddDays(-(days - 1));
        var inRange = entries.Where(e => e.WakeTime.Date >= from && e.WakeTime.Date <= today).ToList();
        var points = new List<ChartPoint>();
        for (var i = 0; i < days; i++)
        {
            var day = from.AddDays(i);
            var dayEntries = inRange.Where(e => e.WakeTime.Date == day).ToList();
            points.Add(new ChartPoint
            {
                Label = day.ToString("d.MM", CultureInfo.InvariantCulture),
                Hours = dayEntries.Sum(e => e.SleepMinutes / 60.0),
                Quality = dayEntries.Count == 0 ? 0 : dayEntries.Average(e => e.Quality),
            });
        }
        return Summary(points, inRange);
    }

    private static PeriodSummary ByMonths(IReadOnlyList<SleepEntry> entries, DateTime today, int months)
    {
        var from = new DateTime(today.Year, today.Month, 1).AddMonths(-(months - 1));
        var inRange = entries.Where(e => e.WakeTime.Date >= from && e.WakeTime.Date <= today).ToList();
        var points = new List<ChartPoint>();
        for (var i = 0; i < months; i++)
        {
            var month = from.AddMonths(i);
            var monthEntries = inRange.Where(e => e.WakeTime.Year == month.Year && e.WakeTime.Month == month.Month).ToList();
            points.Add(new ChartPoint
            {
                Label = month.ToString("MMM", CultureInfo.GetCultureInfo("ru-RU")),
                // за месяц показываем средний сон за ночь, иначе столбики несопоставимы
                Hours = monthEntries.Count == 0 ? 0 : monthEntries.Average(e => e.SleepMinutes / 60.0),
                Quality = monthEntries.Count == 0 ? 0 : monthEntries.Average(e => e.Quality),
            });
        }
        return Summary(points, inRange);
    }

    private static PeriodSummary Summary(List<ChartPoint> points, List<SleepEntry> entries) => new()
    {
        Points = points,
        AvgSleepHours = entries.Count == 0 ? 0 : entries.Average(e => e.SleepMinutes / 60.0),
        AvgQuality = entries.Count == 0 ? 0 : entries.Average(e => e.Quality),
        AvgFallAsleepMinutes = entries.Count == 0 ? 0 : entries.Average(e => e.FallAsleepMinutes),
        EntryCount = entries.Count,
        BestNightHours = entries.Count == 0 ? 0 : entries.Max(e => e.SleepMinutes / 60.0),
    };

    /// <summary>Длительность текстом из часов: «7 ч 20 мин».</summary>
    public static string FormatHours(double hours) => FormatMinutes((int)Math.Round(hours * 60));

    /// <summary>Длительность текстом из минут: «7 ч 20 мин».</summary>
    public static string FormatMinutes(int minutes)
    {
        var h = minutes / 60;
        var m = minutes % 60;
        if (h > 0 && m > 0) return $"{h} ч {m} мин";
        if (h > 0) return $"{h} ч";
        return $"{m} мин";
    }
}
