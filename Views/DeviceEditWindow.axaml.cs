//using Avalonia.Controls;
//using Avalonia.Interactivity;
//using IKAMark.Utils.Aggregations.Abstractions;
//using IKAMark.Utils.Aggregations.Core;
//using IKAMark.Utils.Aggregations.Services;
//using System;
//using System.IO.Ports;
//using System.Linq;

//namespace IKAMark.Utils.Aggregations.Views;

//public partial class DeviceEditWindow : Window
//{
//    private readonly DeviceConfig? _initial;
//    private readonly IPrinterService _printerService;
//    public DeviceConfig? Result { get; private set; }

//    public DeviceEditWindow(IPrinterService printerService) : this(printerService, null) { }

//    public DeviceEditWindow(IPrinterService printerService, DeviceConfig? initial)
//    {
//        InitializeComponent();
//        _printerService = printerService;
//        _initial = initial;

//        FillPorts();
//        FillPrinterNames();

//        if (initial is not null)
//            FillFrom(initial);
//        else
//        {
//            KindBox.SelectedIndex = 0;
//            ConnectionBox.SelectedIndex = 0;
//            PrinterTypeBox.SelectedIndex = 0;
//        }
//    }

//    private void OnShowPrinterList(object? sender, RoutedEventArgs e)
//    {
//        var names = _printerService.GetAvailablePrinterNames();
//        if (names.Count == 0)
//        {
//            PrinterNameBox.Text = "(принтеры не найдены)";
//            return;
//        }

//        // Если принтер один — подставляем сразу
//        if (names.Count == 1)
//        {
//            PrinterNameBox.Text = names[0];
//            return;
//        }

//        // Иначе берём первый из списка (можно расширить до Popup с выбором)
//        PrinterNameBox.Text = names.FirstOrDefault() ?? "";
//    }

//    private void FillFrom(DeviceConfig c)
//    {
//        NameBox.Text = c.Name;
//        AutoConnectBox.IsChecked = c.AutoConnect;
//        KindBox.SelectedIndex = (int)c.Kind;

//        if (c.Kind == DeviceKind.Printer)
//        {
//            PrinterTypeBox.SelectedIndex = (int)c.PrinterType;
//            OnPrinterTypeChanged(null, null!);

//            if (c.PrinterType == PrinterConnectionType.TcpIp)
//            {
//                IpBox.Text = c.IpAddress;
//                TcpPortBox.Text = c.Port.ToString();
//            }
//            else
//            {
//                PrinterNameBox.Text = c.PrinterName;
//            }

//            TemplateBox.Text = c.PrinterTemplate;
//        }
//        else
//        {
//            ConnectionBox.SelectedIndex = (int)c.ConnectionType;
//            OnConnectionChanged(null, null!);

//            if (c.ConnectionType == ScannerConnectionType.ComPort)
//            {
//                PortBox.SelectedItem = c.ComPortName ?? PortBox.Items.OfType<object>().FirstOrDefault();
//                BaudBox.Text = c.BaudRate.ToString();
//            }
//        }
//    }

//    private void FillPorts() => PortBox.ItemsSource = SerialPort.GetPortNames().OrderBy(p => p).ToList();
//    private void FillPrinterNames()
//    {  
//        // Список принтеров показываем через выпадающий список при клике на кнопку "▼" (TODO Refact) 
//    }

//    private void OnRefreshPorts(object? sender, RoutedEventArgs e) => FillPorts();
//    private void OnRefreshPrinters(object? sender, RoutedEventArgs e) => FillPrinterNames();

//    private void OnKindChanged(object? sender, SelectionChangedEventArgs e)
//    {
//        if (ScannerPanel == null || PrinterPanel == null) return;
//        var isPrinter = KindBox.SelectedIndex == 1;
//        ScannerPanel.IsVisible = !isPrinter;
//        PrinterPanel.IsVisible = isPrinter;
//    }

//    private void OnConnectionChanged(object? sender, SelectionChangedEventArgs e)
//    {
//        if (ComPanel == null) return;
//        ComPanel.IsVisible = ConnectionBox.SelectedIndex == 1;
//    }

//    private void OnPrinterTypeChanged(object? sender, SelectionChangedEventArgs e)
//    {
//        if (TcpPanel == null || DriverPanel == null) return;
//        var isTcp = PrinterTypeBox.SelectedIndex == 0;
//        TcpPanel.IsVisible = isTcp;
//        DriverPanel.IsVisible = !isTcp;
//    }

//    private void OnSaveTemplate(object? sender, RoutedEventArgs e)
//    {
//        // Простой диалог сохранения шаблона
//        var name = NameBox.Text?.Trim();
//        if (string.IsNullOrEmpty(name)) name = $"Шаблон {DateTime.Now:HH:mm}";

//        var template = new PrintTemplate
//        {
//            Name = name,
//            Content = TemplateBox.Text ?? "",
//            PrinterType = (PrinterConnectionType)PrinterTypeBox.SelectedIndex,
//        };

//        _printerService.Templates.Add(template);
//        // Сохранение делает сам PrinterService при необходимости
//        // В реальном коде: _printerService.Save();
//    }

//    private void OnSave(object? sender, RoutedEventArgs e)
//    {
//        var config = _initial ?? new DeviceConfig();

//        config.Name = string.IsNullOrWhiteSpace(NameBox.Text) ? $"Устройство {DateTime.Now:dd.MM HH:mm}" : NameBox.Text.Trim();
//        config.Kind = (DeviceKind)KindBox.SelectedIndex;
//        config.AutoConnect = AutoConnectBox.IsChecked ?? true;

//        if (config.Kind == DeviceKind.Printer)
//        {
//            config.PrinterType = (PrinterConnectionType)PrinterTypeBox.SelectedIndex;
//            config.PrinterTemplate = TemplateBox.Text ?? "";

//            if (config.PrinterType == PrinterConnectionType.TcpIp)
//            {
//                config.IpAddress = IpBox.Text;
//                config.Port = int.TryParse(TcpPortBox.Text, out var p) ? p : 9100;
//            }
//            else
//            {
//                config.PrinterName = PrinterNameBox.Text;
//            }
//        }
//        else
//        {
//            config.ConnectionType = (ScannerConnectionType)ConnectionBox.SelectedIndex;
//            if (config.ConnectionType == ScannerConnectionType.ComPort)
//            {
//                config.ComPortName = PortBox.SelectedItem as string;
//                config.BaudRate = int.TryParse(BaudBox.Text, out var baud) && baud > 0 ? baud : 9600;
//            }
//        }

//        Result = config;
//        Close();
//    }

//    private void OnCancel(object? sender, RoutedEventArgs e) => Close();
//}


using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;

namespace IKAMark.Utils.Aggregations.Views;

public partial class DeviceEditWindow : Window
{
    private readonly DeviceConfig? _initial;
    private readonly IPrinterService _printerService;
    public DeviceConfig? Result { get; private set; }

    public DeviceEditWindow(IPrinterService printerService) : this(printerService, null) { }

    public DeviceEditWindow(IPrinterService printerService, DeviceConfig? initial)
    {
        InitializeComponent();
        _printerService = printerService;
        _initial = initial;

        FillPorts();
        FillPrinterNames();

        if (initial is not null)
            FillFrom(initial);
        else
        {
            KindBox.SelectedIndex = 0;
            ConnectionBox.SelectedIndex = 0;
            PrinterTypeBox.SelectedIndex = 0;
        }
    }

    // ── Списки ──

    private void FillPorts() => PortBox.ItemsSource = SerialPort.GetPortNames().OrderBy(p => p).ToList();

    private void FillPrinterNames()
    {
        var names = _printerService.GetAvailablePrinterNames().ToList();

        // Сохраняем выбор, если пользователь уже что-то выделил
        var prev = PrinterNameBox.SelectedItem as string;

        PrinterNameBox.ItemsSource = names;

        if (prev is not null && names.Contains(prev))
            PrinterNameBox.SelectedItem = prev;
        else if (names.Count > 0)
            PrinterNameBox.SelectedItem = names[0]; // автоподстановка первого
    }

    private void OnRefreshPorts(object? sender, RoutedEventArgs e) => FillPorts();
    private void OnRefreshPrinters(object? sender, RoutedEventArgs e) => FillPrinterNames();

    // ── Заполнение из конфига ──

    private void FillFrom(DeviceConfig c)
    {
        NameBox.Text = c.Name;
        AutoConnectBox.IsChecked = c.AutoConnect;
        KindBox.SelectedIndex = (int)c.Kind;

        if (c.Kind == DeviceKind.Printer)
        {
            PrinterTypeBox.SelectedIndex = (int)c.PrinterType;
            OnPrinterTypeChanged(null, null!);

            if (c.PrinterType == PrinterConnectionType.TcpIp)
            {
                IpBox.Text = c.IpAddress;
                TcpPortBox.Text = c.Port.ToString();
            }
            else
            {
                // Имя из конфига: если есть в списке — выделяем, нет — добавляем первым
                var names = (PrinterNameBox.ItemsSource as IEnumerable<string> ?? Enumerable.Empty<string>()).ToList();

                if (!string.IsNullOrEmpty(c.PrinterName) && !names.Contains(c.PrinterName))
                {
                    names.Insert(0, c.PrinterName);
                    PrinterNameBox.ItemsSource = names;
                }

                PrinterNameBox.SelectedItem = c.PrinterName;
            }

            TemplateBox.Text = c.PrinterTemplate;
        }
        else
        {
            ConnectionBox.SelectedIndex = (int)c.ConnectionType;
            OnConnectionChanged(null, null!);

            if (c.ConnectionType == ScannerConnectionType.ComPort)
            {
                PortBox.SelectedItem = c.ComPortName ?? PortBox.Items.OfType<object>().FirstOrDefault();
                BaudBox.Text = c.BaudRate.ToString();
            }
        }
    }

    // ── Переключение панелей ──

    private void OnKindChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ScannerPanel == null || PrinterPanel == null) return;
        var isPrinter = KindBox.SelectedIndex == 1;
        ScannerPanel.IsVisible = !isPrinter;
        PrinterPanel.IsVisible = isPrinter;

        if (isPrinter) FillPrinterNames();
    }

    private void OnConnectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ComPanel == null) return;
        ComPanel.IsVisible = ConnectionBox.SelectedIndex == 1;
    }

    private void OnPrinterTypeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (TcpPanel == null || DriverPanel == null) return;
        var isTcp = PrinterTypeBox.SelectedIndex == 0;
        TcpPanel.IsVisible = isTcp;
        DriverPanel.IsVisible = !isTcp;
    }

    // ── Сохранение шаблона в файл ──

    private async void OnSaveTemplate(object? sender, RoutedEventArgs e)
    {
        var content = TemplateBox.Text ?? "";
        if (content.Length == 0)
        {
            TitleText.Text = "Шаблон пустой — нечего сохранять";
            return;
        }

        var suggested = string.IsNullOrWhiteSpace(NameBox.Text) ? "Шаблон" : NameBox.Text.Trim();

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить шаблон этикетки",
            SuggestedFileName = suggested,
            DefaultExtension = "txt",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Шаблон этикетки") { Patterns = new[] { "*.txt" } }
            }
        });

        if (file is null) return; // пользователь отменил

        try
        {
            await using var stream = await file.OpenWriteAsync();
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync(content);

            TitleText.Text = $"Шаблон сохранён: {file.Name}";
        }
        catch (Exception ex)
        {
            TitleText.Text = $"Ошибка сохранения: {ex.Message}";
        }
    }

    // ── Сохранение устройства ──

    private void OnSave(object? sender, RoutedEventArgs e)
    {
        var config = _initial ?? new DeviceConfig();

        config.Name = string.IsNullOrWhiteSpace(NameBox.Text) ? $"Устройство {DateTime.Now:dd.MM HH:mm}" : NameBox.Text.Trim();
        config.Kind = (DeviceKind)KindBox.SelectedIndex;
        config.AutoConnect = AutoConnectBox.IsChecked ?? true;

        if (config.Kind == DeviceKind.Printer)
        {
            config.PrinterType = (PrinterConnectionType)PrinterTypeBox.SelectedIndex;
            config.PrinterTemplate = TemplateBox.Text ?? "";

            if (config.PrinterType == PrinterConnectionType.TcpIp)
            {
                config.IpAddress = IpBox.Text;
                config.Port = int.TryParse(TcpPortBox.Text, out var p) ? p : 9100;
            }
            else
            {
                // У ComboBox значение живёт в SelectedItem
                config.PrinterName = PrinterNameBox.SelectedItem as string ?? "";
            }
        }
        else
        {
            config.ConnectionType = (ScannerConnectionType)ConnectionBox.SelectedIndex;
            if (config.ConnectionType == ScannerConnectionType.ComPort)
            {
                config.ComPortName = PortBox.SelectedItem as string;
                config.BaudRate = int.TryParse(BaudBox.Text, out var baud) && baud > 0 ? baud : 9600;
            }
        }

        Result = config;
        Close();
    }

    private void OnCancel(object? sender, RoutedEventArgs e) => Close();
}

