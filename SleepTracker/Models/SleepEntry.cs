using System.Globalization;

namespace SleepTracker.Models;

/// <summary>Одна запись сна.</summary>
public class SleepEntry
{
    public long Id { get; set; }

    /// <summary>Когда лёг спать.</summary>
    public DateTime BedTime { get; set; }

    /// <summary>Когда проснулся.</summary>
    public DateTime WakeTime { get; set; }

    /// <summary>Сколько по ощущениям засыпал, минут.</summary>
    public int FallAsleepMinutes { get; set; }

    /// <summary>Оценка сна по 10-балльной шкале.</summary>
    public int Quality { get; set; }

    /// <summary>Примечание, может быть пустым.</summary>
    public string Note { get; set; } = "";

    /// <summary>Фактический сон = время в кровати минус засыпание, минут.</summary>
    public int SleepMinutes
    {
        get
        {
            var timeInBed = (int)(WakeTime - BedTime).TotalMinutes;
            return Math.Max(0, timeInBed - FallAsleepMinutes);
        }
    }

    /// <summary>Длительность сна текстом: «7 ч 20 мин».</summary>
    public string SleepText
    {
        get
        {
            var hours = SleepMinutes / 60;
            var minutes = SleepMinutes % 60;
            if (hours > 0 && minutes > 0) return $"{hours} ч {minutes} мин";
            if (hours > 0) return $"{hours} ч";
            return $"{minutes} мин";
        }
    }

    /// <summary>Заголовок карточки: «Вторник, 17 марта».</summary>
    public string DateText
    {
        get
        {
            var text = WakeTime.ToString("dddd, d MMMM", CultureInfo.GetCultureInfo("ru-RU"));
            return char.ToUpper(text[0], CultureInfo.GetCultureInfo("ru-RU")) + text[1..];
        }
    }

    /// <summary>Строка под длительностью: «23:45 → 07:05 · засыпал 14 мин».</summary>
    public string TimeText =>
        $"{BedTime:HH:mm} → {WakeTime:HH:mm} · засыпал {FallAsleepMinutes} мин";

    /// <summary>Оценка коротко: «8/10».</summary>
    public string QualityText => $"{Quality}/10";

    /// <summary>Показывать ли строку примечания в карточке.</summary>
    public bool HasNote => !string.IsNullOrWhiteSpace(Note);
}
