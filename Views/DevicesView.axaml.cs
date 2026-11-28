using IKAMark.Utils.Aggregations.ViewModels;
using Avalonia.Controls;
using Avalonia.Input;


namespace IKAMark.Utils.Aggregations.Views;

public partial class DevicesView : UserControl
{

    public DevicesView() => InitializeComponent();


    private void OnListDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is not DevicesViewModel vm) return;

        var command = (System.Windows.Input.ICommand)vm.EditCommand;
        if (command.CanExecute(null))
            command.Execute(null);
    }

}
