using Avalonia.Controls;
using IKAMark.Utils.Aggregations.ViewModels;


namespace IKAMark.Utils.Aggregations.Views;


public partial class AggregationView : UserControl
{
    public AggregationView()
    {
        InitializeComponent();

        DataContextChanged += async (_, _) =>
        {
            if (DataContext is AggregationViewModel vm) 
                await vm.LoadAsync(); // партии и черновик — после привязки контекста
        };
    }
}
