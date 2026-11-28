using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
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

                var window = new DeviceEditWindow(initial);
                await window.ShowDialog(owner);      // ← ждём закрытия окна
                tcs.SetResult(window.Result);        // ← и только теперь читаем результат
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });

        return tcs.Task;
    }
}
