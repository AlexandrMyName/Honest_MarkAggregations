using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using IKAMark.Utils.Aggregations.Abstractions;
using IKAMark.Utils.Aggregations.Core;
using IKAMark.Utils.Aggregations.Views;
using System;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Services;

public interface IDeviceEditor
{
    Task<DeviceConfig?> EditAsync(DeviceConfig? initial);
}

public class DeviceEditor : IDeviceEditor
{
    private readonly IPrinterService _printerService;

    public DeviceEditor(IPrinterService printerService)
    {
        _printerService = printerService;
    }

    public Task<DeviceConfig?> EditAsync(DeviceConfig? initial)
    {
        var tcs = new TaskCompletionSource<DeviceConfig?>();

        Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                var owner = (Application.Current?.ApplicationLifetime
                    as IClassicDesktopStyleApplicationLifetime)?.MainWindow
                    ?? throw new InvalidOperationException("Главное окно недоступно");

                var window = new DeviceEditWindow(_printerService, initial);
                await window.ShowDialog(owner);
                tcs.SetResult(window.Result);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }
}