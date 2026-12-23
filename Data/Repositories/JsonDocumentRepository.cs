using IKAMark.Utils.Aggregations.Models; 
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using System.Linq;
using System.IO;
using System;


namespace IKAMark.Utils.Aggregations.Data.Repositories;
 

public interface IDocumentRepository
{
    Task<List<DocumentModel>> LoadAsync();
    Task SaveAsync(IEnumerable<DocumentModel> documents);
}

/// <summary>
/// Хранит документы идентификации в JSON-файле в %AppData%\IKAMark.
/// </summary>
public class JsonDocumentRepository : IDocumentRepository
{

    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IKAMark", "identification_documents.json");


    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // ObservableCollection и ReactiveObject сериализуются как обычные свойства,
        // но читаемые поля лучше оставить только публичными:
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public async Task<List<DocumentModel>> LoadAsync()
    {

        if (!File.Exists(FilePath)) return new List<DocumentModel>();

        try
        { 
            await using var stream = File.OpenRead(FilePath);
            var docs = await JsonSerializer.DeserializeAsync<List<DocumentModel>>(stream, Options);
            return docs ?? new List<DocumentModel>();
        }
        catch (JsonException){
            File.Copy(FilePath, FilePath + ".broken", overwrite: true);
            return new List<DocumentModel>();
        }
    }



    public async Task SaveAsync(IEnumerable<DocumentModel> documents)
    { 
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!); 
        await using var stream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(stream, documents.ToList(), Options);
    }
}