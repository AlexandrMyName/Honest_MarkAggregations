using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using IKAMark.Utils.Aggregations.ViewModels;
using IKAMark.Utils.Aggregations.Views;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Services;

public interface IDbErrorService
{
    /// <summary>Определяет, является ли исключение ошибкой подключения к БД/сервису.</summary>
    bool IsDbConnectionError(Exception ex);

    /// <summary>Показывает окно ошибки, если это ошибка подключения. Иначе — ничего.</summary>
    Task ShowIfDbErrorAsync(Exception ex);
}

public class DbErrorService : IDbErrorService
{
    private readonly INavigationService _navigation;

    public DbErrorService(INavigationService navigation)
    {
        _navigation = navigation;
    }

    public bool IsDbConnectionError(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is NpgsqlException or SocketException or PostgresException)
                return true;
        }
        return false;
    }

    public async Task ShowIfDbErrorAsync(Exception ex)
    {
        if (!IsDbConnectionError(ex)) return;

        var message = BuildMessage(ex);

        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            var owner = GetOwner();
            var dialog = new DbErrorWindow(message, OpenSettings);

            if (owner is not null && owner.IsVisible)
                await dialog.ShowDialog(owner);
            else
                dialog.Show();
        });
    }

    private void OpenSettings()
    {
        _navigation.NavigateTo<SettingsViewModel>();
    }

    private string BuildMessage(Exception ex)
    {
        // Берём корневое исключение — там живой текст причины
        var root = ex;
        while (root.InnerException is not null)
            root = root.InnerException;

        return root.Message;
    }

    private static Window? GetOwner()
    {
        var lifetime = Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime;
        return lifetime?.MainWindow;
    }
}