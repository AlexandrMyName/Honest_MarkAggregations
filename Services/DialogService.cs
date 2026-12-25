using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using IKAMark.Utils.Aggregations.ViewModels;
using IKAMark.Utils.Aggregations.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace IKAMark.Utils.Aggregations.Services;


public interface IDialogService
{
    

    // Модальное окно с одним текстовым полем.Возвращает введённый текст или null при отмене 
    Task<string?> PromptTextAsync(string title, string watermark);
    Task<IReadOnlyList<IStorageFile>?> PickTextFilesAsync();
    Task<IStorageFile?> SaveExcelFileAsync(string suggestedName);

    /// <summary>
    /// Показывает таблицу кодов с родительскими упаковками.
    /// true — пользователь подтвердил расформирование.
    /// </summary>
    Task<bool> ShowParentCodesAsync(IReadOnlyDictionary<string, string> parents);

    Task<bool> ConfirmAsync(string title, string message);
    Task<bool> ConfirmAsync(string title, string message, string okText);

}


public class DialogService : IDialogService
{

    private static Window? MainWindow =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;


    public async Task<bool> ShowParentCodesAsync(IReadOnlyDictionary<string, string> parents)
    {

        var vm = new ParentCodesViewModel();

        foreach (var (code, parent) in parents.OrderBy(p => p.Value, StringComparer.OrdinalIgnoreCase))
            vm.Entries.Add(new ParentCodeEntry { InternalCode = code, ParentCode = parent });

        var window = new ParentCodesWindow { DataContext = vm };
        var lifetime = Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime;

        if (lifetime?.MainWindow is { IsVisible: true } owner)
            await window.ShowDialog(owner);
        else
            window.Show();

        return vm.Confirmed;
    }


    public Task<bool> ConfirmAsync(string title, string message) =>
    ConfirmAsync(title, message, "ОК");


    public async Task<bool> ConfirmAsync(string title, string message, string okText)
    {
        var lifetime = Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime;

        var window = new Window
        {
            Title = title,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };

        var result = false;
        var panel = new StackPanel { Margin = new Thickness(24), Spacing = 16 };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 10,
        };

        var ok = new Button { Content = okText, Width = 120, Height = 36 };
        var cancel = new Button { Content = "Отмена", Width = 120, Height = 36 };
        ok.Click += (_, _) => { result = true; window.Close(); };
        cancel.Click += (_, _) => window.Close();

        // Информационное окно: только «Понятно», выбора нет
        cancel.IsVisible = false;

        buttons.Children.Add(cancel);
        buttons.Children.Add(ok);
        panel.Children.Add(buttons);

        window.Content = panel;

        if (lifetime?.MainWindow is { IsVisible: true } owner)
            await window.ShowDialog(owner);
        else
            window.Show();

        return result;
    }



    public async Task<string?> PromptTextAsync(string title, string watermark)
    {
        var lifetime = Avalonia.Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime;
        var window = new InputWindow(title, watermark);
        var owner = lifetime?.MainWindow;

        if (owner is not null && owner.IsVisible)
        {
            await window.ShowDialog(owner);
            return window.ResultText;
        }

        // Владельца нет — показываем немодально и ждём закрытия
        var tcs = new TaskCompletionSource<string?>();
        window.Closed += (_, _) => tcs.SetResult(window.ResultText);
        window.Show();
        return await tcs.Task;
    }


    public async Task<IReadOnlyList<IStorageFile>?> PickTextFilesAsync()
    {
        var window = MainWindow;
        if (window == null) return null;

        return await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите файлы агрегаций (.txt)",
            AllowMultiple = true,
            FileTypeFilter = new[] { new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } } }
        });
    }


    public async Task<IStorageFile?> SaveExcelFileAsync(string suggestedName)
    {
        var window = MainWindow;
        if (window == null) return null;

        return await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить отчет",
            SuggestedFileName = suggestedName,
            FileTypeChoices = new[] { new FilePickerFileType("Excel File") { Patterns = new[] { "*.xlsx" } } }
        });
    }
}
