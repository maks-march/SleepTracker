using System.Collections.Specialized;
using SleepTracker.Models;

namespace SleepTracker.Pages;

public partial class JournalPage : ContentPage
{
    private readonly SleepStore _store = SleepStore.Instance;

    public JournalPage()
    {
        InitializeComponent();

        EntriesView.ItemsSource = _store.Entries;
        _store.Entries.CollectionChanged += OnEntriesChanged;
        UpdateEmptyState();
    }

    private void OnEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        UpdateEmptyState();

    /// <summary>Показать пустое состояние, когда записей нет.</summary>
    private void UpdateEmptyState() =>
        EmptyView.IsVisible = _store.Entries.Count == 0;

    /// <summary>Тап по «Удалить» на карточке.</summary>
    private void OnDeleteTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: SleepEntry entry })
            _store.Remove(entry);
    }
}
