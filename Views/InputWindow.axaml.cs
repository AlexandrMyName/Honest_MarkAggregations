using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Views;

public partial class InputWindow : Window
{

    public string? ResultText { get; private set; }

    public InputWindow(string title, string watermark)
    {
        Title = title;
        Width = 420;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var panel = new StackPanel { Margin = new Thickness(28), Spacing = 16 };

        var label = new TextBlock
        {
            Text = "Название партии:",
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brush.Parse("#1E293B"),
        };
        panel.Children.Add(label);

        var input = new TextBox { Watermark = watermark, MinHeight = 40 };
        panel.Children.Add(input);

        var ok = new Button
        {
            Content = "ОК",
            Width = 140,
            Height = 40,
            HorizontalAlignment = HorizontalAlignment.Right,
            Background = Brush.Parse("#E0E7FF"),
            Foreground = Brush.Parse("#312E81"),
            FontWeight = FontWeight.SemiBold,
            FontSize = 13,
            CornerRadius = new CornerRadius(0),
            BorderThickness = new Thickness(0),
        };
        ok.Click += (_, _) => Accept();
        input.KeyDown += (_, e) => { if (e.Key == Key.Enter) Accept(); };
        panel.Children.Add(ok);

        Content = panel;
        Opened += (_, _) => input.Focus();

        void Accept()
        {
            ResultText = input.Text?.Trim();
            Close();
        }
    }
}
