using IKAMark.Utils.Aggregations.ViewModels;
using System.Collections.Specialized;
using Avalonia.Threading;
using Avalonia.Controls;
using System;


namespace IKAMark.Utils.Aggregations.Views;


public partial class ImportView : UserControl
{

    private ImportViewModel? _vm;

    public ImportView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        DetachedFromVisualTree += (_, _) => Unsubscribe();
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        Unsubscribe();
        if (DataContext is not ImportViewModel vm) return;

        _vm = vm;
        vm.Logs.CollectionChanged += OnLogsChanged;
    }

    private void OnLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Прокрутка сработает после того, как новый элемент реально встроится в layout
        Dispatcher.UIThread.Post(() => LogScroller?.ScrollToEnd());
    }

    private void Unsubscribe()
    {
        if (_vm?.Logs is { } old)
            old.CollectionChanged -= OnLogsChanged;
        _vm = null;
    }
}
