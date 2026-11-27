using Avalonia.Controls.ApplicationLifetimes;
using System.Collections.Generic;
using Avalonia.Platform.Storage;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia;


namespace IKAMark.Utils.Aggregations.Services;


public interface IDialogService
{
    Task<IReadOnlyList<IStorageFile>?> PickTextFilesAsync();
    Task<IStorageFile?> SaveExcelFileAsync(string suggestedName);
}


public class DialogService : IDialogService
{

    private static Window? MainWindow =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;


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
