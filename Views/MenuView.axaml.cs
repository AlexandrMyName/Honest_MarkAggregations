using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using IKAMark.Utils.Aggregations.ViewModels;

namespace IKAMark.Utils.Aggregations.Views
{
    public partial class MenuView : UserControl
    {
        public MenuView()
        {
            InitializeComponent(); 
            
            
            // Каждое изменение размера окна пересчитывает число колонок сетки
            SizeChanged += (_, e) =>
            {
                if (DataContext is MenuViewModel vm)
                    vm.UpdateColumns(e.NewSize.Width);
            };
        }
    }
}