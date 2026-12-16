using System.Collections.ObjectModel;

namespace SleepTracker.Models;

/// <summary>Хранилище записей сна в памяти приложения.</summary>
public class SleepStore
{
    /// <summary>Единственный экземпляр хранилища.</summary>
    public static SleepStore Instance { get; } = new();

    /// <summary>Все записи; при изменении обновляются все экраны.</summary>
    public ObservableCollection<SleepEntry> Entries { get; } = new();

    /// <summary>Включено ли утреннее напоминание.</summary>
    public bool ReminderEnabled { get; set; }

    private long _nextId = 1;

    private SleepStore()
    {
    }

    /// <summary>Добавить запись в начало списка (свежие сверху).</summary>
    public SleepEntry Add(SleepEntry entry)
    {
        entry.Id = _nextId++;
        Entries.Insert(0, entry);
        return entry;
    }

    /// <summary>Удалить запись.</summary>
    public void Remove(SleepEntry entry) => Entries.Remove(entry);
}
