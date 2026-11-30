using Avalonia.Controls;
using Avalonia.Interactivity;
using IKAMark.Utils.Aggregations.ViewModels;

namespace IKAMark.Utils.Aggregations.Views;

public partial class LabelEditorView : UserControl
{
    public LabelEditorView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LabelEditorViewModel vm)
            await vm.LoadAsync();
    }
}
