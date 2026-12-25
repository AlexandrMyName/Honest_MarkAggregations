using IKAMark.Utils.Aggregations.Data.Repositories;
using IKAMark.Utils.Aggregations.Models; 
using System.Collections.Generic; 
using System.Threading.Tasks;
using System.IO;
using System;


namespace IKAMark.Utils.Aggregations.Services;

 
public interface IPartyService
{
    IReadOnlyList<Party> Parties { get; }
    Task<Party> CreatePartyAsync(string name, string fileName);
    Task ReloadAsync(string? filter = null);
    Task<bool> DeletePartyAsync(long id);
}

public static class PartyMarker
{
    /// <summary>
    /// Пометка партий, созданных этой программой 
    /// </summary>
    public const string Source = "Партия добавлена утилитой IKAMark.Aggregations";
}


public class PartyService : IPartyService
{

    private readonly IPartyRepository _repository;
    private readonly ILogService _log;

    private static readonly string JournalPath = Path.Combine(AppContext.BaseDirectory, "parties_journal.txt");

    public PartyService(IPartyRepository repository, ILogService log)
    {
        _repository = repository;
        _log = log;
    }


    public IReadOnlyList<Party> Parties { get; private set; } = new List<Party>();

    public async Task<bool> DeletePartyAsync(long id)
    {
        var ok = await _repository.DeleteAsync(id);

        if (ok)
        {
            _log.Info($"Партия Id={id} удалена");
            try
            {
                File.AppendAllText(JournalPath,
                    $"{DateTime.Now:dd.MM.yyyy HH:mm:ss}\t{id}\t—\tУДАЛЕНА\n");
            }
            catch { /* журнал не ломает удаление */ }

            await ReloadAsync();
        }
        else
        {
            _log.Warn($"Партия Id={id} не удалена: не найдена или не является партией этой программы");
        }

        return ok;
    }

    public async Task<Party> CreatePartyAsync(string name, string fileName)
    {

        var party = new Party
        {
            Name = name,
            FileName = fileName,
            Gtin = "00000000000000",        // ЗАГЛУШКА: 14 нулей вместо реального GTIN
            DateCreate = DateTime.UtcNow,
            DateProduction = DateTime.UtcNow,
            StatusReason = PartyMarker.Source,
        };


        Party? saved = null;

        try
        {
            saved = await _repository.AddAsync(party);

        }
        catch(Exception ex)
        {
            _log.Info($"Ошибка добавления партиии: " + ex.Message + " " + ex.InnerException?.Message);

        }


        _log.Info($"Создана партия Id={saved.Id} «{saved.Name}»");

        try
        {
            File.AppendAllText(JournalPath,
                $"{saved.DateCreate:dd.MM.yyyy HH:mm:ss}\t{saved.Id}\t{saved.Name}\t{saved.FileName}\n");
        }
        catch(Exception ex)
        {
            // журнал не должен ломать создание
        }

        return saved;
    }

    public async Task ReloadAsync(string? filter = null) =>
        Parties = await _repository.GetAllAsync(filter);
}
