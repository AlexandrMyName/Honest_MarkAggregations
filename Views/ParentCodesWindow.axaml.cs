using Avalonia.Controls;
using IKAMark.Utils.Aggregations.ViewModels;

namespace IKAMark.Utils.Aggregations.Views;

public partial class ParentCodesWindow : Window
{
    public ParentCodesWindow()
    {

        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is ParentCodesViewModel vm)
                vm.RequestClose += () => Close();
        };
    }
}
