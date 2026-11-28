using Avalonia.Controls;
using Avalonia.Interactivity;   // ← добавлено
using IKAMark.Utils.Aggregations.Core;
using System;
using System.IO.Ports;
using System.Linq;

namespace IKAMark.Utils.Aggregations.Views;

public partial class DeviceEditWindow : Window
{
    private readonly DeviceConfig? _initial;

    /// <summary>Результат: null = отмена.</summary>
    public DeviceConfig? Result { get; private set; }

    public DeviceEditWindow() : this(null) { }

    public DeviceEditWindow(DeviceConfig? initial)
    {
        InitializeComponent();
        _initial = initial;
        FillPorts();
        if (initial is not null) FillFrom(initial);
        else ConnectionBox.SelectedIndex = 0;
    }

    private void FillFrom(DeviceConfig c)
    {
        NameBox.Text = c.Name;

        AutoConnectBox.IsChecked = c.AutoConnect;
        KindBox.SelectedIndex = (int)c.Kind;
        ConnectionBox.SelectedIndex = (int)c.ConnectionType;

        if (c.ConnectionType == ScannerConnectionType.ComPort)
        {
            FillPorts();
            PortBox.SelectedItem = c.ComPortName ?? PortBox.Items.OfType<object>().FirstOrDefault();
            BaudBox.Text = c.BaudRate.ToString();
        }
    }

    private void FillPorts() =>
        PortBox.ItemsSource = SerialPort.GetPortNames().OrderBy(p => p).ToList();

    // все три обработчика: EventArgs → RoutedEventArgs
    private void OnRefreshPorts(object? sender, RoutedEventArgs e) => FillPorts();


    private void OnConnectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ComPanel is null) return;   // событие прилетело во время InitializeComponent

        ComPanel.IsVisible = ConnectionBox.SelectedIndex == 1;
    }


    private void OnSave(object? sender, RoutedEventArgs e)
    {
        var config = _initial ?? new DeviceConfig();

        config.Name = string.IsNullOrWhiteSpace(NameBox.Text)
            ? $"Устройство {DateTime.Now:dd.MM HH:mm}"
            : NameBox.Text.Trim();

        // Порядок ComboBoxItem совпадает с порядком членов enum: Scanner, Printer, Camera
        config.Kind = (DeviceKind)KindBox.SelectedIndex;

        config.ConnectionType = ConnectionBox.SelectedIndex == 1
            ? ScannerConnectionType.ComPort
            : ScannerConnectionType.Snapi;

        if (config.ConnectionType == ScannerConnectionType.ComPort)
        {
            config.ComPortName = PortBox.SelectedItem as string;
            config.BaudRate = int.TryParse(BaudBox.Text, out var baud) && baud > 0 ? baud : 9600;
        }

        config.AutoConnect = AutoConnectBox.IsChecked ?? true;

        Result = config;
        Close();
    }


    private void OnCancel(object? sender, RoutedEventArgs e) => Close();
}
