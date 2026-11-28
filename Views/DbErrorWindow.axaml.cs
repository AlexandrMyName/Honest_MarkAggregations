using Avalonia.Controls.Shapes;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia;
using System;


namespace IKAMark.Utils.Aggregations.Views;


public partial class DbErrorWindow : Window
{

    public DbErrorWindow(string message, Action openSettings)
    {
        Title = "Ошибка подключения";
        Width = 480;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brush.Parse("#F8FAFC");

        var root = new Border
        {
            Background = Brush.Parse("#FFFFFF"),
            BorderBrush = Brush.Parse("#E2E8F0"),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(32, 30, 32, 30),
        };

        var content = new StackPanel { Spacing = 16 };

        // Шапка: иконка + заголовок
        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 14,
            VerticalAlignment = VerticalAlignment.Center,
        };

        var iconPanel = new Panel
        {
            Width = 40,
            Height = 40,
            VerticalAlignment = VerticalAlignment.Center,
        };

        iconPanel.Children.Add(new Ellipse
        {
            Width = 40,
            Height = 40,
            Fill = Brush.Parse("#EEF2FF"),
        });

        iconPanel.Children.Add(new Rectangle
        {
            Width = 3.2,
            Height = 15,
            RadiusX = 1.6,
            RadiusY = 1.6,
            Fill = Brush.Parse("#4F46E5"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 5),
        });

        iconPanel.Children.Add(new Ellipse
        {
            Width = 4.2,
            Height = 4.2,
            Fill = Brush.Parse("#4F46E5"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 9, 0, 0),
        });

        header.Children.Add(iconPanel);

        header.Children.Add(new TextBlock
        {
            Text = "Нет соединения с базой данных",
            FontSize = 17,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush.Parse("#0F172A"),
            VerticalAlignment = VerticalAlignment.Center,
        });

        content.Children.Add(header);

        // Текст ошибки
        content.Children.Add(new TextBlock
        {
            Text = message,
            FontSize = 13.5,
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brush.Parse("#334155"),
        });

        // Подсказка
        content.Children.Add(new TextBlock
        {
            Text = "Проверьте адрес и порт сервера в настройках подключений.",
            FontSize = 13,
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brush.Parse("#64748B"),
        });

        root.Child = content;
        Content = root;
    } 
}
